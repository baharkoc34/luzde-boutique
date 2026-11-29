using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace luzdeButik.Migrations
{
    /// <inheritdoc />
    public partial class UrunFotografiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotografYolu",
                table: "Urunler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotografYolu",
                table: "Urunler");
        }
    }
}
