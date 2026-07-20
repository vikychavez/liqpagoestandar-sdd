using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class ZonasDesfavorablesControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public ZonasDesfavorablesControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record ZonaRequest(string? Provincia);
    private record ZonaResponse(Guid Id, string Provincia, bool Activo);

    [Fact]
    public async Task Alta_de_provincia_nueva_la_agrega_a_la_tabla()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest("Chaco"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ZonaResponse>();
        body!.Provincia.Should().Be("Chaco");
    }

    [Fact]
    public async Task Alta_sin_nombre_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest(null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Alta_de_provincia_ya_activa_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest("Formosa"));

        var response = await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest("Formosa"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Baja_logica_deja_de_aplicar_el_item_zona_desfavorable_en_calculos_posteriores()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest("Misiones"));
        var creada = await alta.Content.ReadFromJsonAsync<ZonaResponse>();

        var baja = await client.DeleteAsync($"/api/zonas-desfavorables/{creada!.Id}");
        baja.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var activas = await client.GetFromJsonAsync<List<ZonaResponse>>("/api/zonas-desfavorables?activas=true");
        activas!.Should().NotContain(z => z.Id == creada.Id);
    }

    [Fact]
    public async Task Editar_el_nombre_de_una_provincia_existente_actualiza_el_registro()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest("Jujuy"));
        var creada = await alta.Content.ReadFromJsonAsync<ZonaResponse>();

        var response = await client.PutAsJsonAsync($"/api/zonas-desfavorables/{creada!.Id}", new ZonaRequest("San Salvador de Jujuy"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var actualizada = await response.Content.ReadFromJsonAsync<ZonaResponse>();
        actualizada!.Provincia.Should().Be("San Salvador de Jujuy");
    }
}
