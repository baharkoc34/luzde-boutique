using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace luzdeButik.Migrations
{
    /// <inheritdoc />
    public partial class KadinGiyimRenkleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Renk",
                table: "Urunler",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RenkGrubu",
                table: "Urunler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Renk",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "RenkGrubu",
                table: "Urunler");
        }
    }
}
