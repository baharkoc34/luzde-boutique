using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using LuzdeButik.Models;
using LuzdeButik.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace luzdeButik.Controllers;

public partial class HomeController
{
    [HttpGet]
    public async Task<IActionResult> Giris()
    {
        var oturum = await HttpContext.AuthenticateAsync(MagazaUyelik.Sema);
        return oturum.Succeeded ? RedirectToAction(nameof(Hesabim)) : UyelikGoster("giris");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(MagazaUyelik.FormSiniri)]
    public async Task<IActionResult> Giris(string? eposta, string? parola,
        [FromServices] MagazaUyelikDbContext uyelik,
        [FromServices] IPasswordHasher<MagazaUyesi> ozetleyici,
        CancellationToken iptal)
    {
        var adres = eposta?.Trim() ?? "";
        if (!GecerliEposta(adres) || string.IsNullOrEmpty(parola) || parola.Length > 128)
        {
            ModelState.AddModelError("", "E-posta adresini ve şifreni kontrol et.");
            return UyelikGoster("giris", adres);
        }

        var anahtar = adres.ToUpperInvariant();
        var uye = await uyelik.Uyeler.SingleOrDefaultAsync(kayit => kayit.EpostaAnahtari == anahtar, iptal);
        var sonuc = uye is null
            ? PasswordVerificationResult.Failed
            : ozetleyici.VerifyHashedPassword(uye, uye.ParolaOzeti, parola);

        if (uye is null || sonuc == PasswordVerificationResult.Failed)
        {
            if (uye is null) _ = ozetleyici.HashPassword(new MagazaUyesi(), parola);
            ModelState.AddModelError("", "E-posta adresi veya şifre hatalı.");
            return UyelikGoster("giris", adres);
        }

        if (sonuc == PasswordVerificationResult.SuccessRehashNeeded)
        {
            uye.ParolaOzeti = ozetleyici.HashPassword(uye, parola);
            await uyelik.SaveChangesAsync(iptal);
        }
        await UyeOturumuAcAsync(uye);
        return RedirectToAction(nameof(Hesabim));
    }

    [HttpGet]
    public async Task<IActionResult> UyeOl()
    {
        var oturum = await HttpContext.AuthenticateAsync(MagazaUyelik.Sema);
        return oturum.Succeeded ? RedirectToAction(nameof(Hesabim)) : UyelikGoster("kayit");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(MagazaUyelik.FormSiniri)]
    public async Task<IActionResult> UyeOl(string? eposta, string? parola, string? parolaTekrar,
        [FromServices] MagazaUyelikDbContext uyelik,
        [FromServices] IPasswordHasher<MagazaUyesi> ozetleyici,
        CancellationToken iptal)
    {
        var adres = eposta?.Trim() ?? "";
        if (!GecerliEposta(adres))
            ModelState.AddModelError("", "Geçerli bir e-posta adresi gir.");
       if (parola is null || parola.Length is < 6 or > 128)
             ModelState.AddModelError("", "Şifren 6 ile 128 karakter arasında olmalı.");
        if (parola != parolaTekrar)
            ModelState.AddModelError("", "İki şifre aynı olmalı.");
        if (!ModelState.IsValid || parola is null)
            return UyelikGoster("kayit", adres);

        var uye = new MagazaUyesi { Eposta = adres, EpostaAnahtari = adres.ToUpperInvariant() };
        uye.ParolaOzeti = ozetleyici.HashPassword(uye, parola);
        uyelik.Uyeler.Add(uye);
        try
        {
            await uyelik.SaveChangesAsync(iptal);
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            ModelState.AddModelError("", "Bu e-posta ile kayıt tamamlanamadı. Bir hesabın varsa giriş yap.");
            return UyelikGoster("kayit", adres);
        }

        await UyeOturumuAcAsync(uye);
        return RedirectToAction(nameof(Hesabim));
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = MagazaUyelik.Sema)]
    public IActionResult Hesabim() => UyelikGoster("hesap", User.FindFirst(ClaimTypes.Email)?.Value ?? "");

    [HttpPost]
    [Authorize(AuthenticationSchemes = MagazaUyelik.Sema)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UyelikCikis()
    {
        await HttpContext.SignOutAsync(MagazaUyelik.Sema);
        return RedirectToAction(nameof(Index));
    }

    private IActionResult UyelikGoster(string tur, string eposta = "")
    {
        Response.Headers.CacheControl = "no-store";
        ViewData["GiyimAltKategorileri"] = GiyimAltKategorileri;
        ViewData["CantaAltKategorileri"] = CantaAltKategorileri;
        ViewData["AyakkabiAltKategorileri"] = AyakkabiAltKategorileri;
        ViewData["UyelikSayfasi"] = new MagazaUyelikSayfasi(tur, eposta.Length <= 254 ? eposta : "");
        return View(nameof(Index), new List<Urun>());
    }

    private static bool GecerliEposta(string eposta) =>
        eposta.Length is > 0 and <= 254 && new EmailAddressAttribute().IsValid(eposta);

    private Task UyeOturumuAcAsync(MagazaUyesi uye)
    {
        var kimlik = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, uye.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Email, uye.Eposta)
        ], MagazaUyelik.Sema);
        return HttpContext.SignInAsync(MagazaUyelik.Sema, new ClaimsPrincipal(kimlik));
    }
}
