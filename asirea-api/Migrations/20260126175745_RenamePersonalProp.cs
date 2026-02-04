using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace asirea_api.Migrations
{
    /// <inheritdoc />
    public partial class RenamePersonalProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "Personal",
                newName: "Activo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Personal",
                newName: "Estado");
        }
    }
}
