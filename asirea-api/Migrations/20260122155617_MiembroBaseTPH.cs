using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace asirea_api.Migrations
{
    /// <inheritdoc />
    public partial class MiembroBaseTPH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MiembroDeJunta",
                table: "MiembroDeJunta");

            migrationBuilder.RenameTable(
                name: "MiembroDeJunta",
                newName: "Miembros");

            migrationBuilder.AlterColumn<string>(
                name: "Ocupacion",
                table: "Miembros",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "TipoMiembro",
                table: "Miembros",
                type: "character varying(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Miembros",
                table: "Miembros",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Miembros",
                table: "Miembros");

            migrationBuilder.DropColumn(
                name: "TipoMiembro",
                table: "Miembros");

            migrationBuilder.RenameTable(
                name: "Miembros",
                newName: "MiembroDeJunta");

            migrationBuilder.AlterColumn<string>(
                name: "Ocupacion",
                table: "MiembroDeJunta",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MiembroDeJunta",
                table: "MiembroDeJunta",
                column: "Id");
        }
    }
}
