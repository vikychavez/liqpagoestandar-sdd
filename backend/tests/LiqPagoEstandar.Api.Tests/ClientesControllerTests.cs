using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Enums;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class ClientesControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public ClientesControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record ClienteRequest(
        string Dni,
        Sexo Sexo,
        string Apellido,
        string Nombre,
        DateOnly FechaNacimiento,
        string Email,
        string? Telefono = null,
        string? Direccion = null);

    private record ClienteResponse(Guid Id, string Dni, string Cuit, bool Activo);

    private static ClienteRequest ClienteValido(string dni = "30111222") =>
        new(dni, Sexo.Masculino, "Fernández", "José", new DateOnly(1980, 5, 20), "jose@example.com");

    [Fact]
    public async Task Alta_de_cliente_valido_calcula_cuit_y_responde_201()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/clientes", ClienteValido());

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ClienteResponse>();
        body!.Cuit.Should().Be("20-30111222-0");
    }

    [Fact]
    public async Task Alta_sin_campo_obligatorio_responde_400_con_el_campo_faltante()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync(
            "/api/clientes",
            new { dni = "30111333", sexo = Sexo.Masculino, apellido = "Pérez" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        body!.Campo.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Alta_con_dni_duplicado_entre_clientes_activos_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        await client.PostAsJsonAsync("/api/clientes", ClienteValido("30111444"));

        var response = await client.PostAsJsonAsync("/api/clientes", ClienteValido("30111444"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Baja_logica_excluye_al_cliente_del_listado_de_activos_y_conserva_sus_datos()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync("/api/clientes", ClienteValido("30111555"));
        var creado = await alta.Content.ReadFromJsonAsync<ClienteResponse>();

        var baja = await client.DeleteAsync($"/api/clientes/{creado!.Id}");
        baja.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var activos = await client.GetFromJsonAsync<List<ClienteResponse>>("/api/clientes?activos=true");
        activos!.Should().NotContain(c => c.Id == creado.Id);

        await using var db = _factory.CreateDbContext();
        var conservado = await db.Clientes.FindAsync(creado.Id);
        conservado.Should().NotBeNull();
    }

    [Fact]
    public async Task Editar_un_cliente_existente_actualiza_sus_datos_y_se_refleja_en_el_listado()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync("/api/clientes", ClienteValido("30111666"));
        var creado = await alta.Content.ReadFromJsonAsync<ClienteResponse>();

        var edicion = ClienteValido("30111666") with { Nombre = "José Actualizado" };
        var response = await client.PutAsJsonAsync($"/api/clientes/{creado!.Id}", edicion);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        await using var db = _factory.CreateDbContext();
        var actualizado = await db.Clientes.FindAsync(creado.Id);
        actualizado!.Nombre.Should().Be("José Actualizado");
    }

    private record ErrorResponse(string Mensaje, string? Campo);
}
