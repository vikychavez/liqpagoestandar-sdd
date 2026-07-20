using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Entities;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class AuthLockoutTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthLockoutTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Sexto_intento_tras_5_fallidos_retorna_423_aunque_la_contrasena_sea_correcta()
    {
        await using var db = _factory.CreateDbContext();
        var usuario = new Usuario("contador3");
        usuario.SetPassword("Secreta123!");
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();

        for (var i = 0; i < 5; i++)
        {
            await client.PostAsJsonAsync(
                "/api/auth/login",
                new { nombreUsuario = "contador3", password = "contrasena-incorrecta" });
        }

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { nombreUsuario = "contador3", password = "Secreta123!" });

        response.StatusCode.Should().Be((HttpStatusCode)423);
    }
}
