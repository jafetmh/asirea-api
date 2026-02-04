using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace asirea_api.Migrations
{
    /// <inheritdoc />
    public partial class PropiedadDePersonal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Personal",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaInactivo",
                table: "Personal",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRegistro",
                table: "Personal",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Personal");

            migrationBuilder.DropColumn(
                name: "FechaInactivo",
                table: "Personal");

            migrationBuilder.DropColumn(
                name: "FechaRegistro",
                table: "Personal");
        }
    }
}
