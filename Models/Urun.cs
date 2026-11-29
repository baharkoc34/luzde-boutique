namespace LuzdeButik.Models;

public class Urun
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public string Kategori { get; set; } = string.Empty;

    public string? Renk { get; set; }
    public Guid? RenkGrubu { get; set; }

    public string? FotografYolu { get; set; }
    public string? UsttenFotografYolu { get; set; }
    public string? YandanFotografYolu { get; set; }
    public string? SagdanFotografYolu { get; set; }

    public List<UrunNumaraStok> NumaraStoklari { get; set; } = new();
}

public class UrunNumaraStok
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string Numara { get; set; } = string.Empty;
    public int StokAdedi { get; set; }
}