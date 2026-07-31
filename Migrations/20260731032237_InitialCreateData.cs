using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Formatura.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Turmas_TurmaIdTurma",
                table: "Pedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_Turmas_Empresas_EmpresaIdEmpresa",
                table: "Turmas");

            migrationBuilder.DropIndex(
                name: "IX_Turmas_EmpresaIdEmpresa",
                table: "Turmas");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_TurmaIdTurma",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EmpresaIdEmpresa",
                table: "Turmas");

            migrationBuilder.DropColumn(
                name: "TurmaIdTurma",
                table: "Pedidos");

            migrationBuilder.AlterColumn<decimal>(
                name: "ReceitaTotal",
                table: "RelatorioVendasMensais",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Pedidos",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_Turmas_IdEmpresa",
                table: "Turmas",
                column: "IdEmpresa");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_IdTurma",
                table: "Pedidos",
                column: "IdTurma");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Turmas_IdTurma",
                table: "Pedidos",
                column: "IdTurma",
                principalTable: "Turmas",
                principalColumn: "IdTurma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Turmas_Empresas_IdEmpresa",
                table: "Turmas",
                column: "IdEmpresa",
                principalTable: "Empresas",
                principalColumn: "IdEmpresa",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Turmas_IdTurma",
                table: "Pedidos");

            migrationBuilder.DropForeignKey(
                name: "FK_Turmas_Empresas_IdEmpresa",
                table: "Turmas");

            migrationBuilder.DropIndex(
                name: "IX_Turmas_IdEmpresa",
                table: "Turmas");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_IdTurma",
                table: "Pedidos");

            migrationBuilder.AddColumn<int>(
                name: "EmpresaIdEmpresa",
                table: "Turmas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "ReceitaTotal",
                table: "RelatorioVendasMensais",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Pedidos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<int>(
                name: "TurmaIdTurma",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Turmas_EmpresaIdEmpresa",
                table: "Turmas",
                column: "EmpresaIdEmpresa");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_TurmaIdTurma",
                table: "Pedidos",
                column: "TurmaIdTurma");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Turmas_TurmaIdTurma",
                table: "Pedidos",
                column: "TurmaIdTurma",
                principalTable: "Turmas",
                principalColumn: "IdTurma",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Turmas_Empresas_EmpresaIdEmpresa",
                table: "Turmas",
                column: "EmpresaIdEmpresa",
                principalTable: "Empresas",
                principalColumn: "IdEmpresa",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
