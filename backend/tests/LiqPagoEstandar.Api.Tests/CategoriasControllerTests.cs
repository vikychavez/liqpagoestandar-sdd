using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class CategoriasControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public CategoriasControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record CategoriaRequest(string? Nombre, decimal? ValorHoraConRetiro, decimal? ValorHoraSinRetiro);

    private record CategoriaResponse(Guid Id, string Nombre, decimal ValorHoraConRetiro, decimal ValorHoraSinRetiro, bool Activo);

    [Fact]
    public async Task Alta_de_categoria_valida_responde_201()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync(
            "/api/categorias",
            new CategoriaRequest("Niñera", 10000m, 8000m));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<CategoriaResponse>();
        body!.Nombre.Should().Be("Niñera");
    }

    [Fact]
    public async Task Alta_sin_valor_hora_con_o_sin_retiro_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync(
            "/api/categorias",
            new CategoriaRequest("Cuidadora", 10000m, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Baja_logica_excluye_la_categoria_del_listado_de_activas()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync(
            "/api/categorias",
            new CategoriaRequest("Personal de limpieza", 9000m, 7000m));
        var creada = await alta.Content.ReadFromJsonAsync<CategoriaResponse>();

        var baja = await client.DeleteAsync($"/api/categorias/{creada!.Id}");
        baja.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var activas = await client.GetFromJsonAsync<List<CategoriaResponse>>("/api/categorias?activas=true");
        activas!.Should().NotContain(c => c.Id == creada.Id);
    }

    [Fact]
    public async Task Editar_una_categoria_existente_actualiza_su_valor_hora()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var alta = await client.PostAsJsonAsync(
            "/api/categorias",
            new CategoriaRequest("Chofer", 11000m, 9000m));
        var creada = await alta.Content.ReadFromJsonAsync<CategoriaResponse>();

        var response = await client.PutAsJsonAsync(
            $"/api/categorias/{creada!.Id}",
            new CategoriaRequest("Chofer", 12500m, 9500m));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var actualizada = await response.Content.ReadFromJsonAsync<CategoriaResponse>();
        actualizada!.ValorHoraConRetiro.Should().Be(12500m);
    }
}
