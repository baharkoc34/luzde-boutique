using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LuzdeButik.Services;

public sealed class MagazaUyesi
{
    public long Id { get; set; }
    public string Eposta { get; set; } = "";
    public string EpostaAnahtari { get; set; } = "";
    public string ParolaOzeti { get; set; } = "";
}

public sealed record MagazaUyelikSayfasi(string Tur, string Eposta = "");

public sealed class MagazaUyelikDbContext(DbContextOptions<MagazaUyelikDbContext> options) : DbContext(options)
{
    public DbSet<MagazaUyesi> Uyeler => Set<MagazaUyesi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var uye = modelBuilder.Entity<MagazaUyesi>();
        uye.HasIndex(kayit => kayit.EpostaAnahtari).IsUnique();
        uye.Property(kayit => kayit.Eposta).HasMaxLength(254).IsRequired();
        uye.Property(kayit => kayit.EpostaAnahtari).HasMaxLength(254).IsRequired();
        uye.Property(kayit => kayit.ParolaOzeti).IsRequired();
    }
}

public static class MagazaUyelik
{
    public const string Sema = "LuzdeMagazaUyesi";
    public const string FormSiniri = "LuzdeUyelikFormu";

    public static void MagazaUyeliginiEkle(this WebApplicationBuilder builder)
    {
        var veritabani = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(builder.Environment.ContentRootPath, "luzde-uyelik.db")
        };
        builder.Services.AddDbContext<MagazaUyelikDbContext>(ayarlar =>
            ayarlar.UseSqlite(veritabani.ConnectionString));
        builder.Services.AddScoped<IPasswordHasher<MagazaUyesi>>(_ =>
            new PasswordHasher<MagazaUyesi>(Options.Create(new PasswordHasherOptions
            {
                IterationCount = 210_000
            })));

        builder.Services.AddAuthentication().AddCookie(Sema, ayarlar =>
        {
            ayarlar.Cookie.Name = ".Luzde.MagazaUyesi";
            ayarlar.Cookie.HttpOnly = true;
            ayarlar.Cookie.SameSite = SameSiteMode.Lax;
            ayarlar.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            ayarlar.LoginPath = "/Home/Giris";
            ayarlar.ExpireTimeSpan = TimeSpan.FromHours(8);
            ayarlar.SlidingExpiration = false;
        });

        builder.Services.AddRateLimiter(ayarlar =>
        {
            ayarlar.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            ayarlar.AddPolicy(FormSiniri, baglam => RateLimitPartition.GetFixedWindowLimiter(
                baglam.Connection.RemoteIpAddress?.ToString() ?? "yerel",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 8,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
        });
    }

    public static async Task MagazaUyeliginiHazirlaAsync(this WebApplication uygulama)
    {
        await using var kapsam = uygulama.Services.CreateAsyncScope();
        var uyelik = kapsam.ServiceProvider.GetRequiredService<MagazaUyelikDbContext>();
        await uyelik.Database.EnsureCreatedAsync();
    }
}
