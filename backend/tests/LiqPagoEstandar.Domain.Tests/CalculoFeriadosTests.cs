using FluentAssertions;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CalculoFeriadosTests
{
    [Fact]
    public void Item_feriados_es_valor_hora_base_por_2_por_cantidad_de_horas_en_feriados()
    {
        // AC-34: 10.000 x 2 x 3 = 60.000
        CalculadoraLiquidacion.ItemFeriados(10000m, 2m, 3m).Should().Be(60000m);
    }
}
