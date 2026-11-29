using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace luzdeButik.Migrations
{
    /// <inheritdoc />
    public partial class UrunFotografAcilariVeNumaraStok : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SagdanFotografYolu",
                table: "Urunler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsttenFotografYolu",
                table: "Urunler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YandanFotografYolu",
                table: "Urunler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UrunNumaraStoklari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UrunId = table.Column<int>(type: "INTEGER", nullable: false),
                    Numara = table.Column<string>(type: "TEXT", nullable: false),
                    StokAdedi = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunNumaraStoklari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UrunNumaraStoklari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UrunNumaraStoklari_UrunId_Numara",
                table: "UrunNumaraStoklari",
                columns: new[] { "UrunId", "Numara" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UrunNumaraStoklari");

            migrationBuilder.DropColumn(
                name: "SagdanFotografYolu",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "UsttenFotografYolu",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "YandanFotografYolu",
                table: "Urunler");
        }
    }
}
