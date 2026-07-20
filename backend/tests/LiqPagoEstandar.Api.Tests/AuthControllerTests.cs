using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Entities;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_con_credenciales_validas_retorna_200_y_token()
    {
        await using var db = _factory.CreateDbContext();
        var usuario = new Usuario("contador1");
        usuario.SetPassword("Secreta123!");
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { nombreUsuario = "contador1", password = "Secreta123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        body!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_con_credenciales_invalidas_retorna_401()
    {
        await using var db = _factory.CreateDbContext();
        var usuario = new Usuario("contador2");
        usuario.SetPassword("Secreta123!");
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { nombreUsuario = "contador2", password = "contrasena-incorrecta" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private record LoginResponse(string Token, DateTimeOffset ExpiraEn);
}
