namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Personal interno del estudio contable que se autentica en el sistema (RF-001,
/// RF-002, RF-002a). Todos los usuarios tienen el mismo nivel de acceso sobre todos
/// los Clientes (ver Assumptions del spec).
/// </summary>
public class Usuario
{
    private const int MaxIntentosFallidos = 5;
    private static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);

    public Guid Id { get; private set; }
    public string NombreUsuario { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public int IntentosFallidosConsecutivos { get; private set; }
    public DateTimeOffset? BloqueadoHasta { get; private set; }
    public DateTimeOffset UltimaActividad { get; private set; }

    private Usuario()
    {
    }

    public Usuario(string nombreUsuario)
    {
        Id = Guid.NewGuid();
        NombreUsuario = nombreUsuario;
        UltimaActividad = DateTimeOffset.UtcNow;
    }

    public void SetPassword(string password)
    {
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password)
    {
        return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
    }

    public bool EstaBloqueado(DateTimeOffset ahora)
    {
        return BloqueadoHasta.HasValue && ahora < BloqueadoHasta.Value;
    }

    public void RegistrarIntentoFallido(DateTimeOffset ahora)
    {
        IntentosFallidosConsecutivos++;
        if (IntentosFallidosConsecutivos >= MaxIntentosFallidos)
        {
            BloqueadoHasta = ahora.Add(DuracionBloqueo);
        }
    }

    public void RegistrarIntentoExitoso(DateTimeOffset ahora)
    {
        IntentosFallidosConsecutivos = 0;
        BloqueadoHasta = null;
        UltimaActividad = ahora;
    }
}
