using System.Diagnostics;
using System.Globalization;
using LuzdeButik.Data;
using LuzdeButik.Models;
using luzdeButik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace luzdeButik.Controllers;

public partial class HomeController : Controller
{
    private static readonly string[] GiyimAltKategorileri =
        ["Etek", "Elbise", "Bluz", "Pantolon", "Ceket", "Trençkot"];

    private static readonly string[] CantaAltKategorileri =
        ["Deri Çanta", "Baget Çanta", "Süet Çanta", "Kanvas Çanta", "Kartlık", "Çanta Charmı"];

    private static readonly string[] AyakkabiAltKategorileri =
        ["Babet", "Terlik", "Spor Ayakkabı"];

    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    // Ürün modelinin renk grubu alanı bulunan ve bulunmayan sürümlerini destekler.
    private static readonly System.Reflection.PropertyInfo? RenkGrubuOzelligi =
        typeof(Urun).GetProperty("RenkGrubu");

    private static readonly System.Reflection.PropertyInfo? RenkOzelligi =
        typeof(Urun).GetProperty("Renk");

    private readonly LuzdeDbContext _veritabani;

    public HomeController(LuzdeDbContext veritabani)
    {
        _veritabani = veritabani;
    }

    public async Task<IActionResult> Index(string? kategori, string? altKategori, string? arama = null)
    {
        if (kategori is not ("Kadın Giyim" or "Çanta" or "Ayakkabı"))
        {
            kategori = null;
        }

        var altKategoriler = kategori switch
        {
            "Kadın Giyim" => GiyimAltKategorileri,
            "Çanta" => CantaAltKategorileri,
            "Ayakkabı" => AyakkabiAltKategorileri,
            _ => Array.Empty<string>()
        };

        if (altKategori is not null && !altKategoriler.Contains(altKategori))
        {
            altKategori = null;
        }

        var aranan = arama?.Trim() ?? "";
        if (aranan.Length > 80) aranan = aranan[..80].TrimEnd();

        var sorgu = _veritabani.Urunler.AsNoTracking().OrderByDescending(urun => urun.Id);
        IQueryable<Urun> urunSorgusu = kategori is null ? sorgu : sorgu.Where(urun => urun.Kategori == kategori);
        if (kategori is null && aranan.Length == 0) urunSorgusu = urunSorgusu.Take(8);
        var urunler = await urunSorgusu.ToListAsync();

        if (aranan.Length > 0)
        {
            var sozcukler = aranan.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            const CompareOptions secenekler = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            urunler = urunler.Where(urun => sozcukler.All(sozcuk =>
                Turkce.IndexOf(urun.Ad, sozcuk, secenekler) >= 0 ||
                Turkce.IndexOf(urun.Kategori, sozcuk, secenekler) >= 0)).ToList();
        }
        ViewData["Arama"] = aranan;

        if (altKategori is not null)
        {
            var arananSozcukler = altKategori switch
            {
                "Trençkot" => new[] { "Trenç" },
                "Deri Çanta" => new[] { "Deri" },
                "Baget Çanta" => new[] { "Baget", "Baguette" },
                "Süet Çanta" => new[] { "Süet" },
                "Kanvas Çanta" => new[] { "Kanvas", "Canvas" },
                "Çanta Charmı" => new[] { "Charm", "Çanta Süsü" },
                "Spor Ayakkabı" => new[] { "Spor Ayakkabı", "Sneaker" },
                _ => new[] { altKategori }
            };

            urunler = urunler.Where(urun => arananSozcukler.Any(sozcuk =>
                Turkce.IndexOf(urun.Ad, sozcuk, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0
            )).ToList();
        }

        ViewData["Kategori"] = kategori;
        ViewData["AltKategori"] = altKategori;
        ViewData["GiyimAltKategorileri"] = GiyimAltKategorileri;
        ViewData["CantaAltKategorileri"] = CantaAltKategorileri;
        ViewData["AyakkabiAltKategorileri"] = AyakkabiAltKategorileri;

        var kartlar = urunler
            .GroupBy(urun =>
            {
                var grup = RenkGrubuOzelligi?.GetValue(urun);
                return (Grup: grup, TekilId: grup is null ? urun.Id : 0);
            })
            .Select(grup => grup.FirstOrDefault(urun => !string.IsNullOrWhiteSpace(urun.FotografYolu)) ?? grup.First())
            .ToList();

        if (kategori is null && aranan.Length == 0)
        {
            ViewData["YeniGelenler"] = await sorgu
                .Where(urun => urun.Kategori == "Kadın Giyim")
                .ToListAsync();
        }

        return View(kartlar);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var urunler = _veritabani.Urunler.AsNoTracking();
        var urun = await urunler
            .Include(u => u.NumaraStoklari)
            .SingleOrDefaultAsync(u => u.Id == id);

        if (urun is null)
        {
            return NotFound();
        }

        List<Urun> renkler = [urun];
        if (urun.Kategori == "Kadın Giyim" && RenkGrubuOzelligi?.GetValue(urun) is Guid grup)
        {
            renkler = await urunler
                .Where(u => u.Kategori == urun.Kategori && EF.Property<Guid?>(u, "RenkGrubu") == grup)
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        var renkAdlari = renkler
            .Select(u => (u.Id, Renk: RenkOzelligi?.GetValue(u) as string))
            .Where(renk => !string.IsNullOrWhiteSpace(renk.Renk))
            .ToDictionary(renk => renk.Id, renk => renk.Renk!);

        ViewData["Kategori"] = urun.Kategori;
        ViewData["GiyimAltKategorileri"] = GiyimAltKategorileri;
        ViewData["CantaAltKategorileri"] = CantaAltKategorileri;
        ViewData["AyakkabiAltKategorileri"] = AyakkabiAltKategorileri;
        ViewData["DetayUrun"] = urun;
        ViewData["RenkAdlari"] = renkAdlari;

        return View(nameof(Index), renkler);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
