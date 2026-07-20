using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoZonaDesfavorableTests
{
    [Fact]
    public void Item_zona_desfavorable_es_31_por_ciento_de_sueldo_basico_mas_antiguedad()
    {
        // AC-32: (360.000+14.400) x 0,31 = 116.064
        CalculadoraLiquidacion.ItemZonaDesfavorable(360000m, 14400m, 0.31m, provinciaActiva: true)
            .Should().Be(116064m);
    }

    [Fact]
    public void Item_zona_desfavorable_es_cero_si_la_provincia_no_esta_activa()
    {
        CalculadoraLiquidacion.ItemZonaDesfavorable(360000m, 14400m, 0.31m, provinciaActiva: false)
            .Should().Be(0m);
    }
}
