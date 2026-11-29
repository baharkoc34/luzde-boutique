using LuzdeButik.Models;
using Microsoft.EntityFrameworkCore;

namespace LuzdeButik.Data;

public class LuzdeDbContext : DbContext
{
    public LuzdeDbContext(DbContextOptions<LuzdeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<UrunNumaraStok> UrunNumaraStoklari => Set<UrunNumaraStok>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Urun>()
            .HasMany(urun => urun.NumaraStoklari)
            .WithOne()
            .HasForeignKey(stok => stok.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UrunNumaraStok>()
            .HasIndex(stok => new { stok.UrunId, stok.Numara })
            .IsUnique();
    }
}
