using System.Security.Cryptography;
using LuzdeButik.Data;
using LuzdeButik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuzdeButik.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SiparisController(LuzdeDbContext veritabani) : Controller
{
    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(32_768)]
    public async Task<IActionResult> Olustur([FromBody] SiparisGirisi? istek, CancellationToken iptal)
    {
        if (istek is null || !ModelState.IsValid || istek.IstekId == Guid.Empty ||
            istek.Kalemler is null || istek.Kalemler.Count is < 1 or > 50 ||
            istek.Kalemler.Any(kalem => kalem is null))
        {
            return BadRequest(new { mesaj = "Teslimat bilgilerini ve sepetteki adetleri kontrol et." });
        }

        var onceki = await IstegiBul(istek.IstekId, iptal);
        if (onceki is not null)
        {
            return Ok(TakipBilgisi(onceki));
        }

        var urunIdleri = istek.Kalemler.Select(kalem => kalem.UrunId).Distinct().ToArray();
        var urunler = await veritabani.Urunler.AsNoTracking()
            .Where(urun => urunIdleri.Contains(urun.Id))
            .Include(urun => urun.NumaraStoklari)
            .ToDictionaryAsync(urun => urun.Id, iptal);
        var siparis = new Siparis
        {
            IstekId = istek.IstekId,
            Numara = "LUZDE-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(12)),
            AdSoyad = istek.AdSoyad.Trim(),
            Telefon = istek.Telefon.Trim(),
            Adres = istek.Adres.Trim(),
            Durum = SiparisDurumu.Alindi,
            KayitZamaniUtc = DateTime.UtcNow,
            GuncellemeKodu = Guid.NewGuid()
        };
        var secimler = new HashSet<(int UrunId, string? Beden)>();

        foreach (var kalem in istek.Kalemler)
        {
            var beden = string.IsNullOrWhiteSpace(kalem.Beden) ? null : kalem.Beden.Trim();
            if (!secimler.Add((kalem.UrunId, beden)))
            {
                return BadRequest(new { mesaj = "Sepetinde aynı ürün seçimi birden fazla satırda görünüyor." });
            }
            if (!urunler.TryGetValue(kalem.UrunId, out var urun))
            {
                return Conflict(new { mesaj = "Sepetindeki bir ürün artık satışta değil." });
            }

            var stok = urun.NumaraStoklari.FirstOrDefault(secenek => secenek.Numara == beden);
            var secimGecerli = urun.Kategori == "Çanta" ? beden is null : stok?.StokAdedi >= kalem.Adet;
            if (!secimGecerli)
            {
                return Conflict(new { mesaj = $"{urun.Ad} için beden, numara veya stok bilgisi değişti." });
            }

            // Ürün bilgilerini siparişe kopyala. Fiyat değişse veya ürün silinse de sipariş okunabilir.
            var birimKurus = decimal.ToInt64(decimal.Round(urun.Fiyat * 100, 0, MidpointRounding.AwayFromZero));
            siparis.Kalemler.Add(new SiparisKalemi
            {
                UrunId = urun.Id,
                UrunAdi = urun.Ad,
                Renk = urun.Renk,
                Beden = beden,
                Adet = kalem.Adet,
                BirimKurus = birimKurus
            });
        }

        siparis.ToplamKurus = siparis.Kalemler.Sum(kalem => checked(kalem.BirimKurus * kalem.Adet));
        if (siparis.ToplamKurus < 0 || siparis.ToplamKurus != istek.BeklenenToplamKurus)
        {
            return Conflict(new { mesaj = "Sepetindeki fiyat değişti. Ürünü yeniden sepete ekleyip toplamı kontrol et." });
        }

        veritabani.Siparisler.Add(siparis);
        try
        {
            await veritabani.SaveChangesAsync(iptal);
        }
        catch (DbUpdateException)
        {
            var ayniIstek = await IstegiBul(istek.IstekId, iptal);
            if (ayniIstek is null) throw;
            return Ok(TakipBilgisi(ayniIstek));
        }
        return Ok(TakipBilgisi(siparis));
    }

    [HttpGet]
    public async Task<IActionResult> Takip(string? numara, CancellationToken iptal)
    {
        numara = numara?.Trim().ToUpperInvariant();
        if (numara is null || numara.Length != 30 || !numara.StartsWith("LUZDE-", StringComparison.Ordinal))
        {
            return NotFound();
        }

        var siparis = await veritabani.Siparisler.AsNoTracking()
            .Where(kayit => kayit.Numara == numara)
            .Select(kayit => new
            {
                numara = kayit.Numara,
                durum = (int)kayit.Durum,
                firma = kayit.KargoFirmasi,
                takipNo = kayit.KargoTakipNumarasi,
                toplamKurus = kayit.ToplamKurus,
                adet = kayit.Kalemler.Sum(kalem => kalem.Adet)
            })
            .SingleOrDefaultAsync(iptal);
        return siparis is null ? NotFound() : Ok(siparis);
    }

    private Task<Siparis?> IstegiBul(Guid id, CancellationToken iptal) =>
        veritabani.Siparisler.AsNoTracking().Include(siparis => siparis.Kalemler)
            .SingleOrDefaultAsync(siparis => siparis.IstekId == id, iptal);

    private static object TakipBilgisi(Siparis siparis) => new
    {
        numara = siparis.Numara,
        durum = (int)siparis.Durum,
        toplamKurus = siparis.ToplamKurus,
        adet = siparis.Kalemler.Sum(kalem => kalem.Adet)
    };
}
