using FluentAssertions;
using LiqPagoEstandar.Domain.Entities;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class UsuarioPasswordTests
{
    [Fact]
    public void SetPassword_hashea_la_contrasena_con_bcrypt_y_nunca_la_guarda_en_texto_plano()
    {
        var usuario = new Usuario("contador1");

        usuario.SetPassword("Secreta123!");

        usuario.PasswordHash.Should().NotBeNullOrEmpty();
        usuario.PasswordHash.Should().NotBe("Secreta123!");
        usuario.PasswordHash.Should().StartWith("$2");
    }

    [Fact]
    public void VerifyPassword_retorna_true_cuando_la_contrasena_es_correcta()
    {
        var usuario = new Usuario("contador1");
        usuario.SetPassword("Secreta123!");

        usuario.VerifyPassword("Secreta123!").Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_retorna_false_cuando_la_contrasena_es_incorrecta()
    {
        var usuario = new Usuario("contador1");
        usuario.SetPassword("Secreta123!");

        usuario.VerifyPassword("otra-contrasena").Should().BeFalse();
    }
}
