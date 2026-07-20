using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoHorasExtraTests
{
    [Fact]
    public void Item_horas_extra_es_valor_hora_base_por_1_50_por_cantidad_de_horas()
    {
        // AC-33: 10.000 x 1,50 x 8 = 120.000
        CalculadoraLiquidacion.ItemHorasExtra(10000m, 1.50m, 8m).Should().Be(120000m);
    }
}
