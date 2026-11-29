using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace luzdeButik.Migrations
{
    /// <inheritdoc />
    public partial class SiparisleriEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IstekId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Numara = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Adres = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    KayitZamaniUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ToplamKurus = table.Column<long>(type: "INTEGER", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    KargoFirmasi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    KargoTakipNumarasi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    GuncellemeKodu = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiparisKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SiparisId = table.Column<int>(type: "INTEGER", nullable: false),
                    UrunId = table.Column<int>(type: "INTEGER", nullable: false),
                    UrunAdi = table.Column<string>(type: "TEXT", nullable: false),
                    Renk = table.Column<string>(type: "TEXT", nullable: true),
                    Beden = table.Column<string>(type: "TEXT", nullable: true),
                    Adet = table.Column<int>(type: "INTEGER", nullable: false),
                    BirimKurus = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisKalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_SiparisId",
                table: "SiparisKalemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_IstekId",
                table: "Siparisler",
                column: "IstekId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_Numara",
                table: "Siparisler",
                column: "Numara",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiparisKalemleri");

            migrationBuilder.DropTable(
                name: "Siparisler");
        }
    }
}
