using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymFlow.ContextoBD.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAsistencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_ASISTENCIA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DniIngresado = table.Column<int>(type: "int", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: true),
                    Resultado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_ASISTENCIA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_ASISTENCIA_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_ASISTENCIA_ClienteId_FechaHora",
                table: "T_ASISTENCIA",
                columns: new[] { "ClienteId", "FechaHora" });

            migrationBuilder.CreateIndex(
                name: "IX_T_ASISTENCIA_FechaHora",
                table: "T_ASISTENCIA",
                column: "FechaHora");

            migrationBuilder.CreateIndex(
                name: "IX_T_ASISTENCIA_Resultado",
                table: "T_ASISTENCIA",
                column: "Resultado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_ASISTENCIA");
        }
    }
}
