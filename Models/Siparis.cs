using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LuzdeButik.Models;

public enum SiparisDurumu
{
    Alindi,
    Hazirlaniyor,
    KargoyaVerildi,
    TeslimEdildi
}

public static class SiparisDurumlari
{
    public static string Ad(this SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => "Sipariş alındı",
        SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
        SiparisDurumu.KargoyaVerildi => "Kargoya verildi",
        SiparisDurumu.TeslimEdildi => "Teslim edildi",
        _ => "Durum bilinmiyor"
    };
}

[Index(nameof(Numara), IsUnique = true)]
[Index(nameof(IstekId), IsUnique = true)]
public class Siparis
{
    public int Id { get; set; }
    public Guid IstekId { get; set; }
    [MaxLength(30)] public string Numara { get; set; } = "";
    [MaxLength(100)] public string AdSoyad { get; set; } = "";
    [MaxLength(32)] public string Telefon { get; set; } = "";
    [MaxLength(500)] public string Adres { get; set; } = "";
    public DateTime KayitZamaniUtc { get; set; }
    public long ToplamKurus { get; set; }
    public SiparisDurumu Durum { get; set; }
    [MaxLength(100)] public string? KargoFirmasi { get; set; }
    [MaxLength(100)] public string? KargoTakipNumarasi { get; set; }
    [ConcurrencyCheck] public Guid GuncellemeKodu { get; set; }
    public List<SiparisKalemi> Kalemler { get; set; } = [];
}

public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public int UrunId { get; set; }
    public string UrunAdi { get; set; } = "";
    public string? Renk { get; set; }
    public string? Beden { get; set; }
    public int Adet { get; set; }
    public long BirimKurus { get; set; }
}

public class SiparisGirisi
{
    public Guid IstekId { get; set; }
    [Required, StringLength(100)] public string AdSoyad { get; set; } = "";
    [Required, Phone, StringLength(32)] public string Telefon { get; set; } = "";
    [Required, StringLength(500)] public string Adres { get; set; } = "";
    public long BeklenenToplamKurus { get; set; }
    public List<SiparisGirisKalemi> Kalemler { get; set; } = [];
}

public class SiparisGirisKalemi
{
    [Range(1, int.MaxValue)] public int UrunId { get; set; }
    [StringLength(32)] public string? Beden { get; set; }
    [Range(1, 99)] public int Adet { get; set; }
}

public class SiparisDurumFormu
{
    public Guid GuncellemeKodu { get; set; }
    [EnumDataType(typeof(SiparisDurumu))]
    public SiparisDurumu Durum { get; set; }
    [StringLength(100)] public string? KargoFirmasi { get; set; }
    [StringLength(100)] public string? KargoTakipNumarasi { get; set; }
}
