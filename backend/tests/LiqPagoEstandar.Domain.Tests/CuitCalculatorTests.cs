using FluentAssertions;
using LiqPagoEstandar.Domain.Enums;
using LiqPagoEstandar.Domain.Services;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class CuitCalculatorTests
{
    [Fact]
    public void Calcula_el_cuit_de_un_hombre_con_prefijo_20()
    {
        CuitCalculator.Calculate("30123456", Sexo.Masculino).Should().Be("20-30123456-3");
    }

    [Fact]
    public void Calcula_el_cuit_de_una_mujer_con_prefijo_27()
    {
        // Caso borde: el dígito verificador calculado da 11, que se normaliza a 0.
        CuitCalculator.Calculate("12345678", Sexo.Femenino).Should().Be("27-12345678-0");
    }

    [Fact]
    public void Cuando_el_verificador_calculado_es_10_el_prefijo_pasa_a_23()
    {
        CuitCalculator.Calculate("00000001", Sexo.Masculino).Should().Be("23-00000001-9");
    }

    [Fact]
    public void Completa_con_ceros_a_la_izquierda_un_dni_de_7_digitos()
    {
        CuitCalculator.Calculate("5000000", Sexo.Masculino).Should().Be("20-05000000-2");
    }
}
