using LuzdeButik.Data;
using LuzdeButik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuzdeButik.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = LuzdeButik.Services.SiparisYonetimi.Sema)]
public class UrunlerController : Controller
{
    private const long FotografBoyutSiniri = 5 * 1024 * 1024;

    private readonly LuzdeDbContext _veritabani;
    private readonly IWebHostEnvironment _ortam;

    public UrunlerController(LuzdeDbContext veritabani, IWebHostEnvironment ortam)
    {
        _veritabani = veritabani;
        _ortam = ortam;
    }

    public async Task<IActionResult> Index()
    {
        var urunler = await _veritabani.Urunler.ToListAsync();
        return View(urunler);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new Urun());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(90 * 1024 * 1024)]
    public async Task<IActionResult> Ekle(
        [Bind("Ad,Fiyat,Kategori")] Urun urun,
        IFormFile? fotograf,
        IFormFile? usttenFotograf,
        IFormFile? sagdanFotograf,
        IFormFile? soldanFotograf)
    {
        UrunBilgileriniKontrolEt(urun);
        if (urun.Kategori == "Kadın Giyim")
        {
            return await GiyimEkle(urun);
        }

        urun.NumaraStoklari = await StoklariOku(urun.Kategori);
        var fotograflar = FotograflariKontrolEt(
            fotograf, usttenFotograf, sagdanFotograf, soldanFotograf);

        if (!ModelState.IsValid)
        {
            return View(urun);
        }

        await FotograflariKaydet(urun, fotograflar);

        _veritabani.Urunler.Add(urun);
        await _veritabani.SaveChangesAsync();

        TempData["PanelMesaji"] = "Ürün eklendi";
        TempData["PanelUrunAdi"] = urun.Ad;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var urun = await _veritabani.Urunler
            .Include(u => u.NumaraStoklari)
            .SingleOrDefaultAsync(u => u.Id == id);
        return urun is null ? NotFound() : View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(
        [FromRoute] int id,
        [Bind("Ad,Fiyat,Kategori")] Urun form,
        IFormFile? fotograf,
        IFormFile? usttenFotograf,
        IFormFile? sagdanFotograf,
        IFormFile? soldanFotograf)
    {
        var urun = await _veritabani.Urunler
            .Include(u => u.NumaraStoklari)
            .SingleOrDefaultAsync(u => u.Id == id);

        if (urun is null)
        {
            return NotFound();
        }

        UrunBilgileriniKontrolEt(form);
        if (form.Kategori == "Kadın Giyim")
        {
            var alanlar = await Request.ReadFormAsync();
            GiyimBilgileriniOku(form, alanlar, "giyim[0]");
            if (urun.RenkGrubu is Guid grup)
            {
                var renkler = await _veritabani.Urunler
                    .Where(u => u.RenkGrubu == grup && u.Id != id)
                    .Select(u => u.Renk).ToListAsync();
                var karsilastirici = StringComparer.Create(
                    System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), true);
                if (renkler.Contains(form.Renk, karsilastirici))
                {
                    ModelState.AddModelError("giyim[0].Renk", "Bu renk zaten kayıtlı.");
                }
            }
        }
        else
        {
            form.NumaraStoklari = await StoklariOku(form.Kategori);
        }
        var fotograflar = FotograflariKontrolEt(
            fotograf, usttenFotograf, sagdanFotograf, soldanFotograf);

        if (!ModelState.IsValid)
        {
            form.Id = id;
            form.FotografYolu = urun.FotografYolu;
            form.UsttenFotografYolu = urun.UsttenFotografYolu;
            form.SagdanFotografYolu = urun.SagdanFotografYolu;
            form.YandanFotografYolu = urun.YandanFotografYolu;
            return View(form);
        }

        urun.Ad = form.Ad;
        urun.Fiyat = form.Fiyat;
        urun.Kategori = form.Kategori;
        urun.Renk = form.Renk;
        urun.RenkGrubu = form.Kategori == "Kadın Giyim" ? urun.RenkGrubu ?? Guid.NewGuid() : null;

        foreach (var eskiStok in urun.NumaraStoklari.ToArray())
        {
            var yeniStok = form.NumaraStoklari.Find(s => s.Numara == eskiStok.Numara);
            if (yeniStok is null)
            {
                _veritabani.UrunNumaraStoklari.Remove(eskiStok);
            }
            else
            {
                eskiStok.StokAdedi = yeniStok.StokAdedi;
            }
        }

        foreach (var yeniStok in form.NumaraStoklari)
        {
            if (!urun.NumaraStoklari.Any(s => s.Numara == yeniStok.Numara))
            {
                urun.NumaraStoklari.Add(yeniStok);
            }
        }

        await FotograflariKaydet(urun, fotograflar);
        await _veritabani.SaveChangesAsync();

        TempData["PanelMesaji"] = "Ürün güncellendi";
        TempData["PanelUrunAdi"] = urun.Ad;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil([FromRoute] int id)
    {
        var urun = await _veritabani.Urunler.FindAsync(id);

        if (urun is not null)
        {
            _veritabani.Urunler.Remove(urun);
            await _veritabani.SaveChangesAsync();

            TempData["PanelMesaji"] = "Ürün silindi";
            TempData["PanelUrunAdi"] = urun.Ad;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FotografKaldir([FromRoute] int id, string? aci)
    {
        var urun = await _veritabani.Urunler.FindAsync(id);

        if (urun is null)
        {
            return NotFound();
        }

        switch (aci)
        {
            case null:
            case "kapak":
                urun.FotografYolu = null;
                break;
            case "ustten":
                urun.UsttenFotografYolu = null;
                break;
            case "sagdan":
                urun.SagdanFotografYolu = null;
                break;
            case "soldan":
                urun.YandanFotografYolu = null;
                break;
            default:
                return BadRequest();
        }

        await _veritabani.SaveChangesAsync();

        TempData["PanelMesaji"] = "Fotoğraf kaldırıldı";
        TempData["PanelUrunAdi"] = urun.Ad;

        return RedirectToAction(nameof(Duzenle), new { id });
    }

    private async Task<IActionResult> GiyimEkle(Urun urun)
    {
        var form = await Request.ReadFormAsync();
        var renkler = new List<Urun>();
        var fotograflar = new List<Dictionary<string, (IFormFile Dosya, string Uzanti)>>();
        var grup = Guid.NewGuid();

        for (var i = 0; i < 4; i++)
        {
            var alan = $"giyim[{i}]";
            if (!form.ContainsKey($"{alan}.Renk"))
            {
                break;
            }

            var renk = new Urun { Ad = urun.Ad, Fiyat = urun.Fiyat,
                Kategori = urun.Kategori, RenkGrubu = grup };
            GiyimBilgileriniOku(renk, form, alan);
            renkler.Add(renk);
            fotograflar.Add(FotograflariKontrolEt(
                form.Files.GetFile($"{alan}.fotograf"),
                form.Files.GetFile($"{alan}.usttenFotograf"),
                form.Files.GetFile($"{alan}.sagdanFotograf"),
                form.Files.GetFile($"{alan}.soldanFotograf"), alan + "."));
        }

        if (renkler.Count == 0 || form.Keys.Any(k =>
            k.StartsWith("giyim[", StringComparison.OrdinalIgnoreCase) &&
            !Enumerable.Range(0, renkler.Count).Any(i =>
                k.StartsWith($"giyim[{i}].", StringComparison.OrdinalIgnoreCase))))
        {
            ModelState.AddModelError("giyim", "Bir ila dört renk ekle.");
        }

        if (renkler.Select(r => r.Renk).Distinct(StringComparer.Create(
            System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), true)).Count() != renkler.Count)
        {
            ModelState.AddModelError("giyim", "Her renk adını bir kez gir.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["GiyimRenkleri"] = renkler;
            return View(nameof(Ekle), urun);
        }

        for (var i = 0; i < renkler.Count; i++)
        {
            await FotograflariKaydet(renkler[i], fotograflar[i]);
        }

        _veritabani.Urunler.AddRange(renkler);
        await _veritabani.SaveChangesAsync();
        TempData["PanelMesaji"] = "Ürün eklendi";
        TempData["PanelUrunAdi"] = urun.Ad;
        return RedirectToAction(nameof(Index));
    }

    private void GiyimBilgileriniOku(Urun urun, IFormCollection form, string alan)
    {
        urun.Renk = form[$"{alan}.Renk"].ToString().Trim();
        if (urun.Renk.Length is < 1 or > 60)
        {
            ModelState.AddModelError($"{alan}.Renk", "1–60 karakterlik bir renk adı gir.");
        }

        foreach (var beden in new[] { "36", "38", "40", "42" })
        {
            var anahtar = $"{alan}.Stok[{beden}]";
            if (!form.TryGetValue(anahtar, out var deger))
            {
                continue;
            }

            if (deger.Count != 1 || !int.TryParse(deger[0], out var adet) || adet < 0)
            {
                ModelState.AddModelError(anahtar, "Sıfır veya daha büyük bir tam sayı gir.");
                adet = 0;
            }

            urun.NumaraStoklari.Add(new UrunNumaraStok { Numara = beden, StokAdedi = adet });
        }

        if (urun.NumaraStoklari.Count == 0)
        {
            ModelState.AddModelError($"{alan}.Beden", "En az bir beden seç.");
        }
    }

    private async Task<List<UrunNumaraStok>> StoklariOku(string kategori)
    {
        var sonuc = new List<UrunNumaraStok>();
        if (kategori != "Ayakkabı")
        {
            return sonuc;
        }

        var form = await Request.ReadFormAsync();
        foreach (var numara in new[] { "36", "37", "38", "39", "40" })
        {
            var deger = form[$"stoklar[{numara}]"];
            if (deger.Count == 0)
            {
                continue;
            }

            if (deger.Count != 1 || !int.TryParse(deger[0], out var adet) || adet < 0)
            {
                ModelState.AddModelError("stoklar", $"{numara} numara için sıfır veya daha büyük bir tam sayı gir.");
                continue;
            }

            sonuc.Add(new UrunNumaraStok { Numara = numara, StokAdedi = adet });
        }

        return sonuc;
    }

    private void UrunBilgileriniKontrolEt(Urun urun)
    {
        if (string.IsNullOrWhiteSpace(urun.Ad))
        {
            ModelState.AddModelError(nameof(Urun.Ad), "Ürün adını gir.");
        }

        if (urun.Fiyat <= 0)
        {
            ModelState.AddModelError(nameof(Urun.Fiyat), "Fiyat sıfırdan büyük olmalı.");
        }

        if (urun.Kategori is not ("Kadın Giyim" or "Çanta" or "Ayakkabı"))
        {
            ModelState.AddModelError(nameof(Urun.Kategori), "Bir kategori seç.");
        }
    }

    private Dictionary<string, (IFormFile Dosya, string Uzanti)> FotograflariKontrolEt(
        IFormFile? fotograf,
        IFormFile? usttenFotograf,
        IFormFile? sagdanFotograf,
        IFormFile? soldanFotograf, string alanOneki = "")
    {
        var alanlar = new (string Alan, IFormFile? Dosya)[]
        {
            (nameof(fotograf), fotograf),
            (nameof(usttenFotograf), usttenFotograf),
            (nameof(sagdanFotograf), sagdanFotograf),
            (nameof(soldanFotograf), soldanFotograf)
        };

        var sonuc = new Dictionary<string, (IFormFile Dosya, string Uzanti)>();

        foreach (var (alan, dosya) in alanlar)
        {
            if (dosya is null)
            {
                continue;
            }

            var uzanti = FotografUzantisiniBelirle(dosya, alanOneki + alan);

            if (uzanti is not null)
            {
                sonuc.Add(alan, (dosya, uzanti));
            }
        }

        return sonuc;
    }

    private string? FotografUzantisiniBelirle(IFormFile fotograf, string alan)
    {
        if (fotograf.Length < 8 || fotograf.Length > FotografBoyutSiniri)
        {
            ModelState.AddModelError(alan, "Geçerli ve en fazla 5 MB boyutunda bir fotoğraf seç.");
            return null;
        }

        using var akim = fotograf.OpenReadStream();
        byte[] baslik = new byte[(int)Math.Min(fotograf.Length, 16)];
        akim.ReadExactly(baslik);

        byte[] pngBasligi = [137, 80, 78, 71, 13, 10, 26, 10];

        if (baslik.AsSpan(0, 8).SequenceEqual(pngBasligi))
        {
            return ".png";
        }

        if (baslik[0] == 255 && baslik[1] == 216 && baslik[2] == 255)
        {
            return ".jpg";
        }

        if (baslik.Length >= 16 &&
            baslik.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            baslik.AsSpan(8, 4).SequenceEqual("WEBP"u8))
        {
            var tur = baslik.AsSpan(12, 4);
            if (tur.SequenceEqual("VP8 "u8) || tur.SequenceEqual("VP8L"u8) ||
                tur.SequenceEqual("VP8X"u8))
            {
                return ".webp";
            }
        }

        ModelState.AddModelError(alan, "JPG, PNG veya WebP biçiminde bir fotoğraf seç.");
        return null;
    }

    private async Task FotograflariKaydet(
        Urun urun, Dictionary<string, (IFormFile Dosya, string Uzanti)> fotograflar)
    {
        if (fotograflar.TryGetValue("fotograf", out var kapak))
        {
            urun.FotografYolu = await FotografKaydet(kapak.Dosya, kapak.Uzanti);
        }

        if (fotograflar.TryGetValue("usttenFotograf", out var ustten))
        {
            urun.UsttenFotografYolu = await FotografKaydet(ustten.Dosya, ustten.Uzanti);
        }

        if (fotograflar.TryGetValue("sagdanFotograf", out var sagdan))
        {
            urun.SagdanFotografYolu = await FotografKaydet(sagdan.Dosya, sagdan.Uzanti);
        }

        if (fotograflar.TryGetValue("soldanFotograf", out var soldan))
        {
            urun.YandanFotografYolu = await FotografKaydet(soldan.Dosya, soldan.Uzanti);
        }
    }

    private async Task<string> FotografKaydet(IFormFile fotograf, string uzanti)
    {
        var klasor = Path.Combine(_ortam.WebRootPath, "urun-fotograflari");
        Directory.CreateDirectory(klasor);

        var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
        var dosyaYolu = Path.Combine(klasor, dosyaAdi);

        await using var hedef = new FileStream(dosyaYolu, FileMode.CreateNew);
        await fotograf.CopyToAsync(hedef);

        return $"/urun-fotograflari/{dosyaAdi}";
    }
}