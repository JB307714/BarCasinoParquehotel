using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Libreria.LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class SegundaMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_NombreCompletoVO_NombreCompletoId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "NombreCompletoVO");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_NombreCompletoId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "NombreCompletoId",
                table: "Usuarios");

            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Usuarios");

            migrationBuilder.AddColumn<int>(
                name: "NombreCompletoId",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "NombreCompletoVO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NombreCompletoVO", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NombreCompletoId",
                table: "Usuarios",
                column: "NombreCompletoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_NombreCompletoVO_NombreCompletoId",
                table: "Usuarios",
                column: "NombreCompletoId",
                principalTable: "NombreCompletoVO",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
