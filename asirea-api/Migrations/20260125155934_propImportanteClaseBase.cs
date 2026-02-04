using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace asirea_api.Migrations
{
    /// <inheritdoc />
    public partial class propImportanteClaseBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Importante",
                table: "ContenidoBase",
                type: "boolean",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Importante",
                table: "ContenidoBase");
        }
    }
}
