using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackProjetoFinal.Migrations
{
    /// <inheritdoc />
    public partial class VinculandoPratoAoClienteERefeicao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefeicaoId",
                table: "Pratos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Pratos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pratos_RefeicaoId",
                table: "Pratos",
                column: "RefeicaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pratos_UsuarioId",
                table: "Pratos",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pratos_Refeicoes_RefeicaoId",
                table: "Pratos",
                column: "RefeicaoId",
                principalTable: "Refeicoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pratos_Usuarios_UsuarioId",
                table: "Pratos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pratos_Refeicoes_RefeicaoId",
                table: "Pratos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pratos_Usuarios_UsuarioId",
                table: "Pratos");

            migrationBuilder.DropIndex(
                name: "IX_Pratos_RefeicaoId",
                table: "Pratos");

            migrationBuilder.DropIndex(
                name: "IX_Pratos_UsuarioId",
                table: "Pratos");

            migrationBuilder.DropColumn(
                name: "RefeicaoId",
                table: "Pratos");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Pratos");
        }
    }
}
