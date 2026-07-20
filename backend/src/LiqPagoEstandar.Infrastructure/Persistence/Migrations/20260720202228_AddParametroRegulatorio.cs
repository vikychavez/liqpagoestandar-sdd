using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LiqPagoEstandar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddParametroRegulatorio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ParametrosRegulatorios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PorcentajeZonaDesfavorable = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    PorcentajeAntiguedad = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    MultiplicadorHorasExtra = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    MultiplicadorFeriados = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    ModificadoPorUsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModificadoEn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametrosRegulatorios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ParametrosRegulatorios",
                columns: new[] { "Id", "ModificadoEn", "ModificadoPorUsuarioId", "MultiplicadorFeriados", "MultiplicadorHorasExtra", "PorcentajeAntiguedad", "PorcentajeZonaDesfavorable" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(2026, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), 2m, 1.50m, 0.01m, 0.31m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParametrosRegulatorios");
        }
    }
}
