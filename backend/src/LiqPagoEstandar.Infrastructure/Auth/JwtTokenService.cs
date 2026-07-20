using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LiqPagoEstandar.Infrastructure.Auth;

public record TokenResult(string Token, DateTimeOffset ExpiraEn);

/// <summary>
/// Emite y valida los JWT de sesión (RF-001, RF-002). La expiración es deslizante:
/// cada request autenticado dentro de la ventana vigente recibe un token renovado
/// (ver Api/Middleware/SessionRenewalMiddleware, T020); si no hay actividad dentro
/// de SessionInactivityHours, el token deja de ser válido y se exige nuevo login.
/// </summary>
public class JwtTokenService
{
    public const string ClaimUsuarioId = ClaimTypes.NameIdentifier;

    private readonly string _signingKey;
    private readonly TimeSpan _sessionInactivity;

    public JwtTokenService(IConfiguration configuration)
    {
        _signingKey = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Falta configurar Jwt:SigningKey");
        _sessionInactivity = TimeSpan.FromHours(configuration.GetValue("Jwt:SessionInactivityHours", 24.0));
    }

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(_signingKey));

    public TokenResult GenerateToken(Usuario usuario, DateTimeOffset ahora)
    {
        var expiraEn = ahora.Add(_sessionInactivity);
        var claims = new[]
        {
            new Claim(ClaimUsuarioId, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario)
        };

        var credentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiraEn.UtcDateTime,
            signingCredentials: credentials);

        return new TokenResult(new JwtSecurityTokenHandler().WriteToken(token), expiraEn);
    }
}
