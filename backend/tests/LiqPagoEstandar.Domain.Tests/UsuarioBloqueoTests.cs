using FluentAssertions;
using LiqPagoEstandar.Domain.Entities;
using Xunit;

namespace LiqPagoEstandar.Domain.Tests;

public class UsuarioBloqueoTests
{
    private static Usuario CrearUsuarioConPassword(string password = "Secreta123!")
    {
        var usuario = new Usuario("contador1");
        usuario.SetPassword(password);
        return usuario;
    }

    [Fact]
    public void EstaBloqueado_es_false_para_un_usuario_recien_creado()
    {
        var usuario = CrearUsuarioConPassword();

        usuario.EstaBloqueado(DateTimeOffset.UtcNow).Should().BeFalse();
    }

    [Fact]
    public void Tras_4_intentos_fallidos_el_usuario_no_esta_bloqueado_todavia()
    {
        var usuario = CrearUsuarioConPassword();
        var ahora = DateTimeOffset.UtcNow;

        for (var i = 0; i < 4; i++)
        {
            usuario.RegistrarIntentoFallido(ahora);
        }

        usuario.EstaBloqueado(ahora).Should().BeFalse();
    }

    [Fact]
    public void Al_quinto_intento_fallido_consecutivo_el_usuario_queda_bloqueado_15_minutos()
    {
        var usuario = CrearUsuarioConPassword();
        var ahora = DateTimeOffset.UtcNow;

        for (var i = 0; i < 5; i++)
        {
            usuario.RegistrarIntentoFallido(ahora);
        }

        usuario.EstaBloqueado(ahora).Should().BeTrue();
        usuario.BloqueadoHasta.Should().Be(ahora.AddMinutes(15));
    }

    [Fact]
    public void El_bloqueo_se_libera_automaticamente_pasados_los_15_minutos()
    {
        var usuario = CrearUsuarioConPassword();
        var ahora = DateTimeOffset.UtcNow;

        for (var i = 0; i < 5; i++)
        {
            usuario.RegistrarIntentoFallido(ahora);
        }

        usuario.EstaBloqueado(ahora.AddMinutes(15).AddSeconds(1)).Should().BeFalse();
    }

    [Fact]
    public void Un_login_exitoso_resetea_el_contador_de_intentos_fallidos()
    {
        var usuario = CrearUsuarioConPassword();
        var ahora = DateTimeOffset.UtcNow;

        usuario.RegistrarIntentoFallido(ahora);
        usuario.RegistrarIntentoFallido(ahora);
        usuario.RegistrarIntentoExitoso(ahora);

        usuario.IntentosFallidosConsecutivos.Should().Be(0);
        usuario.EstaBloqueado(ahora).Should().BeFalse();
    }
}
