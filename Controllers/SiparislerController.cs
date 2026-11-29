using System.Security.Claims;
using LuzdeButik.Data;
using LuzdeButik.Models;
using LuzdeButik.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuzdeButik.Controllers;

[Authorize(AuthenticationSchemes = SiparisYonetimi.Sema)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SiparislerController(LuzdeDbContext veritabani, IConfiguration ayarlar) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int sayfa = 1, CancellationToken iptal = default)
    {
        const int sayfaBoyutu = 25;
        var sorgu = veritabani.Siparisler.AsNoTracking();
        var adet = await sorgu.CountAsync(iptal);
        var sonSayfa = Math.Max(1, (adet + sayfaBoyutu - 1) / sayfaBoyutu);
        sayfa = Math.Clamp(sayfa, 1, sonSayfa);
        ViewData["Sayfa"] = sayfa;
        ViewData["SonSayfa"] = sonSayfa;
        return View(await sorgu.OrderByDescending(siparis => siparis.Id)
            .Skip((sayfa - 1) * sayfaBoyutu).Take(sayfaBoyutu).ToListAsync(iptal));
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id, CancellationToken iptal)
    {
        var siparis = await veritabani.Siparisler.AsNoTracking().Include(kayit => kayit.Kalemler)
            .SingleOrDefaultAsync(kayit => kayit.Id == id, iptal);
        return siparis is null ? NotFound() : View(siparis);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumuGuncelle(int id, SiparisDurumFormu form, CancellationToken iptal)
    {
        var siparis = await veritabani.Siparisler.SingleOrDefaultAsync(kayit => kayit.Id == id, iptal);
        if (siparis is null) return NotFound();
        if (!ModelState.IsValid || !Enum.IsDefined(form.Durum))
        {
            TempData["SiparisHata"] = "Durumu, firma adını ve takip numarasını kontrol et.";
            return RedirectToAction(nameof(Detay), new { id });
        }
        if (siparis.GuncellemeKodu != form.GuncellemeKodu)
        {
            TempData["SiparisHata"] = "Sipariş bu sırada güncellendi. Son durumu kontrol edip yeniden kaydet.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        siparis.Durum = form.Durum;
        siparis.KargoFirmasi = form.KargoFirmasi?.Trim();
        siparis.KargoTakipNumarasi = form.KargoTakipNumarasi?.Trim();
        siparis.GuncellemeKodu = Guid.NewGuid();
        try
        {
            await veritabani.SaveChangesAsync(iptal);
            TempData["SiparisMesaj"] = "Sipariş durumu kaydedildi.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["SiparisHata"] = "Sipariş bu sırada güncellendi. Son durumu kontrol edip yeniden kaydet.";
        }
        return RedirectToAction(nameof(Detay), new { id });
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Giris(string? returnUrl)
    {
        ViewData["DonusYolu"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View();
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(8192)]
    public async Task<IActionResult> Giris(string? parola, string? returnUrl)
    {
        var ozet = ayarlar[SiparisYonetimi.ParolaAyari];
        if (!SiparisYonetimi.ParolaDogru(parola, ozet))
        {
            ViewData["DonusYolu"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            ViewData["GirisHata"] = string.IsNullOrEmpty(ozet)
                ? "Sipariş yönetimi parolası henüz ayarlanmadı."
                : "Parola hatalı.";
            return View();
        }

        var kimlik = new ClaimsIdentity([new Claim(ClaimTypes.Name, "Luzde Yönetim")], SiparisYonetimi.Sema);
        await HttpContext.SignInAsync(SiparisYonetimi.Sema, new ClaimsPrincipal(kimlik));
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(SiparisYonetimi.Sema);
        return RedirectToAction(nameof(Giris));
    }
}
