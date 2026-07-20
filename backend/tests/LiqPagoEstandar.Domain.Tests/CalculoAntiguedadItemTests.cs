using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoAntiguedadItemTests
{
    [Fact]
    public void Item_antiguedad_es_sueldo_basico_dividido_100_por_anios_de_antiguedad()
    {
        // AC-31: (360.000/100) x 4 años = 14.400 (porcentaje default 1% = 0,01)
        CalculadoraLiquidacion.ItemAntiguedad(360000m, 4, 0.01m).Should().Be(14400m);
    }

    [Fact]
    public void Item_antiguedad_es_cero_si_no_hay_anios_de_antiguedad()
    {
        // AC-31: (360.000/100) x 0 años = 0
        CalculadoraLiquidacion.ItemAntiguedad(360000m, 0, 0.01m).Should().Be(0m);
    }
}
