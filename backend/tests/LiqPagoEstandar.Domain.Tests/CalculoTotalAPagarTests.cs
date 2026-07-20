using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoTotalAPagarTests
{
    [Fact]
    public void Total_a_pagar_es_la_suma_de_los_cinco_items()
    {
        // AC-35: 360.000 + 60.000 + 120.000 + 14.400 + 116.064 = 670.464
        CalculadoraLiquidacion.TotalAPagar(
            totalHorasNormales: 360000m,
            itemHorasExtra: 120000m,
            itemAntiguedad: 14400m,
            itemFeriados: 60000m,
            itemZonaDesfavorable: 116064m
        ).Should().Be(670464m);
    }
}
