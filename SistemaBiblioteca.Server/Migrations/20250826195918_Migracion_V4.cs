using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaBiblioteca.Server.Migrations
{
    /// <inheritdoc />
    public partial class Migracion_V4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rol_Usuario",
                table: "Rol");

            migrationBuilder.DropIndex(
                name: "IX_Rol_Rol",
                table: "Rol");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Rol");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Rol",
                table: "Usuario",
                column: "Rol");

            migrationBuilder.AddForeignKey(
                name: "FK_Rol_Usuario",
                table: "Usuario",
                column: "Rol",
                principalTable: "Rol",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rol_Usuario",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Usuario_Rol",
                table: "Usuario");

            migrationBuilder.AddColumn<int>(
                name: "Rol",
                table: "Rol",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Rol",
                table: "Rol",
                column: "Rol");

            migrationBuilder.AddForeignKey(
                name: "FK_Rol_Usuario",
                table: "Rol",
                column: "Rol",
                principalTable: "Usuario",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
