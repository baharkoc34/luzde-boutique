using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LuzdeButik.Services;

public static class SiparisYonetimi
{
    public const string Sema = "LuzdeSiparisYonetimi";
    public const string ParolaAyari = "Luzde:SiparisYonetimParolaOzeti";

    public static void SiparisYonetiminiEkle(this WebApplicationBuilder builder)
    {
        var klasor = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!string.IsNullOrEmpty(klasor))
        {
            builder.Configuration.AddJsonFile(Path.Combine(klasor, "LuzdeButik", "siparis-yonetimi.json"),
                optional: true, reloadOnChange: false);
        }
        builder.Services.AddAuthentication().AddCookie(Sema, ayarlar =>
        {
            ayarlar.Cookie.Name = ".Luzde.SiparisYonetimi";
            ayarlar.Cookie.HttpOnly = true;
            ayarlar.Cookie.SameSite = SameSiteMode.Lax;
            ayarlar.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            ayarlar.LoginPath = "/Siparisler/Giris";
            ayarlar.ExpireTimeSpan = TimeSpan.FromHours(8);
        });
    }

    public static bool ParolaDogru(string? parola, string? kayit)
    {
        if (string.IsNullOrEmpty(parola) || parola.Length > 128 || kayit is null) return false;
        var parcalar = kayit.Split(':');
        if (parcalar.Length != 2 || parcalar[0].Length != 32 || parcalar[1].Length != 64) return false;

        try
        {
            var tuz = Convert.FromHexString(parcalar[0]);
            var beklenen = Convert.FromHexString(parcalar[1]);
            var hesaplanan = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, 600_000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
