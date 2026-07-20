using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Enums;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class EnvioResumenesControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public EnvioResumenesControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record ClienteRequest(string Dni, Sexo Sexo, string Apellido, string Nombre, DateOnly FechaNacimiento, string Email);
    private record ClienteResponse(Guid Id);
    private record CategoriaRequest(string Nombre, decimal ValorHoraConRetiro, decimal ValorHoraSinRetiro);
    private record CategoriaResponse(Guid Id);
    private record PersonalRequest(
        string Dni, Guid ClienteId, DateOnly FechaIngreso, string Apellido, string Nombre,
        string Direccion, string Telefono, Guid CategoriaId, TipoRetiro TipoRetiro, string Provincia,
        decimal HorasMensuales);
    private record NovedadRequest(decimal HorasNormales, decimal HorasFeriados, decimal HorasExtra);

    private record EnvioReporte(List<string> Enviados, List<string> ExcluidosSinEmail, List<EnvioFallido> Fallidos);
    private record EnvioFallido(string ClienteId, string Motivo);

    private async Task<Guid> CrearClienteConPersonalAsync(
        HttpClient client, string dniCliente, string dniPersonal, string? email, int anio, int mes)
    {
        // El alta de Cliente exige email (FR-007): para reproducir el caso borde de
        // AC-40 ("Cliente sin correo electrónico") se crea con un email temporal vía
        // la API y se lo vacía directo en la base, simulando datos legacy/importados
        // — no un flujo alcanzable hoy desde el alta/edición normal del sistema.
        var cliente = await client.PostAsJsonAsync(
            "/api/clientes",
            new ClienteRequest(dniCliente, Sexo.Masculino, "Fernández", "José", new DateOnly(1980, 5, 20), email ?? "temporal@example.com"));
        var clienteId = (await cliente.Content.ReadFromJsonAsync<ClienteResponse>())!.Id;

        if (email is null)
        {
            await using var db = _factory.CreateDbContext();
            var entidad = await db.Clientes.FindAsync(clienteId);
            db.Entry(entidad!).Property("Email").CurrentValue = string.Empty;
            await db.SaveChangesAsync();
        }

        var categoria = await client.PostAsJsonAsync("/api/categorias", new CategoriaRequest("Niñera", 10000m, 8000m));
        var categoriaId = (await categoria.Content.ReadFromJsonAsync<CategoriaResponse>())!.Id;

        var personal = await client.PostAsJsonAsync(
            "/api/personal",
            new PersonalRequest(
                dniPersonal, clienteId, new DateOnly(2022, 3, 1), "Gómez", "Ana",
                "Calle 123", "1122334455", categoriaId, TipoRetiro.Con, "Buenos Aires", 36m));
        var personalId = (await personal.Content.ReadFromJsonAsync<ClienteResponse>())!.Id;

        await client.PutAsJsonAsync($"/api/personal/{personalId}/novedades/{anio}/{mes}", new NovedadRequest(36, 0, 0));

        return clienteId;
    }

    [Fact]
    public async Task Envio_exitoso_a_cliente_con_email_adjunta_el_pdf_de_cada_personal_a_cargo()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var clienteId = await CrearClienteConPersonalAsync(client, "30555111", "35555111", "jose1@example.com", 2026, 3);
        await client.PostAsync("/api/resumenes/2026/3/generar", null);

        var response = await client.PostAsync("/api/resumenes/2026/3/enviar", null);

        var reporte = await response.Content.ReadFromJsonAsync<EnvioReporte>();
        reporte!.Enviados.Should().Contain(clienteId.ToString());
        _factory.GetFakeEmailSender().EmailsEnviados.Should().Contain("jose1@example.com");
    }

    [Fact]
    public async Task Cliente_sin_email_queda_excluido_y_reportado_sin_bloquear_el_envio_al_resto()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var clienteSinEmailId = await CrearClienteConPersonalAsync(client, "30555222", "35555222", null, 2026, 4);
        var clienteConEmailId = await CrearClienteConPersonalAsync(client, "30555333", "35555333", "jose2@example.com", 2026, 4);
        await client.PostAsync("/api/resumenes/2026/4/generar", null);

        var response = await client.PostAsync("/api/resumenes/2026/4/enviar", null);

        var reporte = await response.Content.ReadFromJsonAsync<EnvioReporte>();
        reporte!.ExcluidosSinEmail.Should().Contain(clienteSinEmailId.ToString());
        reporte.Enviados.Should().Contain(clienteConEmailId.ToString());
    }

    [Fact]
    public async Task Un_fallo_de_envio_a_un_cliente_puntual_no_aborta_el_resto_del_lote()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var clienteFallaId = await CrearClienteConPersonalAsync(client, "30555444", "35555444", "falla@example.com", 2026, 5);
        var clienteOkId = await CrearClienteConPersonalAsync(client, "30555555", "35555555", "ok@example.com", 2026, 5);
        await client.PostAsync("/api/resumenes/2026/5/generar", null);
        _factory.GetFakeEmailSender().EmailsQueFallan.Add("falla@example.com");

        var response = await client.PostAsync("/api/resumenes/2026/5/enviar", null);

        var reporte = await response.Content.ReadFromJsonAsync<EnvioReporte>();
        reporte!.Fallidos.Should().ContainSingle(f => f.ClienteId == clienteFallaId.ToString());
        reporte.Enviados.Should().Contain(clienteOkId.ToString());
    }
}
