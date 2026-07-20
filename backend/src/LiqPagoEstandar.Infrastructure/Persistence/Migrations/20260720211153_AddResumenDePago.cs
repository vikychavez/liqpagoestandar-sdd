using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LiqPagoEstandar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddResumenDePago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ResumenesDePago",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    SueldoBasicoNormal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalHorasNormales = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Antiguedad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ZonaDesfavorable = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HorasExtraItem = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Feriados = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAPagar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstadoEnvio = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResumenesDePago", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResumenesDePago_PersonalId_Anio_Mes",
                table: "ResumenesDePago",
                columns: new[] { "PersonalId", "Anio", "Mes" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResumenesDePago");
        }
    }
}
