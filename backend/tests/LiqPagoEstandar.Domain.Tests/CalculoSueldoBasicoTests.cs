using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoSueldoBasicoTests
{
    [Fact]
    public void Sueldo_basico_normal_es_horas_mensuales_por_valor_hora()
    {
        // AC-28: 36 horas mensuales x 10.000 valor hora = 360.000
        CalculadoraLiquidacion.SueldoBasicoNormal(36m, 10000m).Should().Be(360000m);
    }
}
