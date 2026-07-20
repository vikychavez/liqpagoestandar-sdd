using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoAntiguedadTests
{
    [Fact]
    public void Antiguedad_es_la_cantidad_de_anios_completos_transcurridos()
    {
        // AC-30: ingreso 22/05/2022, fecha actual 13/07/2026 -> 4 años
        var fechaIngreso = new DateOnly(2022, 5, 22);
        var fechaActual = new DateOnly(2026, 7, 13);

        CalculadoraLiquidacion.AntiguedadEnAnios(fechaIngreso, fechaActual).Should().Be(4);
    }

    [Fact]
    public void Antiguedad_es_cero_si_todavia_no_se_cumplio_un_anio_completo()
    {
        // AC-30: ingreso 20/12/2025, fecha actual 13/07/2026 -> 0 años
        var fechaIngreso = new DateOnly(2025, 12, 20);
        var fechaActual = new DateOnly(2026, 7, 13);

        CalculadoraLiquidacion.AntiguedadEnAnios(fechaIngreso, fechaActual).Should().Be(0);
    }
}
