using LiqPagoEstandar.Application.Auth;
using LiqPagoEstandar.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(AuthService authService, JwtTokenService jwtTokenService)
    {
        _authService = authService;
        _jwtTokenService = jwtTokenService;
    }

    public record LoginRequest(string NombreUsuario, string Password);

    public record LoginResponse(string Token, DateTimeOffset ExpiraEn);

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var ahora = DateTimeOffset.UtcNow;
        var usuario = await _authService.LoginAsync(request.NombreUsuario, request.Password, ahora);
        var token = _jwtTokenService.GenerateToken(usuario, ahora);
        return Ok(new LoginResponse(token.Token, token.ExpiraEn));
    }
}
