using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoTotalHorasNormalesTests
{
    [Fact]
    public void Total_horas_normales_es_horas_normales_trabajadas_por_valor_hora()
    {
        // AC-29: 36 horas normales trabajadas x 10.000 valor hora = 360.000
        CalculadoraLiquidacion.TotalHorasNormales(36m, 10000m).Should().Be(360000m);
    }
}
