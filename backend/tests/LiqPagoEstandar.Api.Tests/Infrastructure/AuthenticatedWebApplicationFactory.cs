using System.Net.Http.Headers;
using System.Net.Http.Json;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Api.Tests.Infrastructure;

/// <summary>
/// Extiende el fixture base agregando un helper para obtener un HttpClient con un
/// Bearer token válido, dado que toda la API (salvo /api/auth/login) requiere
/// autenticación desde la Historia 9 (T020).
/// </summary>
public class AuthenticatedWebApplicationFactory : CustomWebApplicationFactory
{
    private const string TestUsername = "test-user";
    private const string TestPassword = "Test-Password123!";

    public async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        await using (var db = CreateDbContext())
        {
            if (!await db.Usuarios.AnyAsync(u => u.NombreUsuario == TestUsername))
            {
                var usuario = new Usuario(TestUsername);
                usuario.SetPassword(TestPassword);
                db.Usuarios.Add(usuario);
                await db.SaveChangesAsync();
            }
        }

        var client = CreateClient();
        var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { nombreUsuario = TestUsername, password = TestPassword });
        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResult>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
        return client;
    }

    private record LoginResult(string Token, DateTimeOffset ExpiraEn);
}
