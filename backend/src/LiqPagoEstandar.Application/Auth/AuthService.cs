using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.Auth;

/// <summary>
/// Orquesta el caso de uso de login (RF-001, RF-002a): busca al Usuario, valida el
/// bloqueo temporal antes que la contraseña (para que un sexto intento con la
/// contraseña correcta siga bloqueado), y delega el hashing/verificación y la
/// lógica de intentos fallidos a la propia entidad Usuario.
/// </summary>
public class AuthService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AuthService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Usuario> LoginAsync(string nombreUsuario, string password, DateTimeOffset ahora)
    {
        var usuario = await _usuarioRepository.FindByUsernameAsync(nombreUsuario);
        if (usuario is null)
        {
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");
        }

        if (usuario.EstaBloqueado(ahora))
        {
            throw new AccountLockedException(
                "Cuenta bloqueada temporalmente por intentos fallidos de login",
                usuario.BloqueadoHasta!.Value);
        }

        if (!usuario.VerifyPassword(password))
        {
            usuario.RegistrarIntentoFallido(ahora);
            await _usuarioRepository.SaveChangesAsync();
            throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");
        }

        usuario.RegistrarIntentoExitoso(ahora);
        await _usuarioRepository.SaveChangesAsync();
        return usuario;
    }
}
