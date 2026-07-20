using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Enums;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class NovedadesControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public NovedadesControllerTests(AuthenticatedWebApplicationFactory factory)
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
    private record PersonalResponse(Guid Id);

    private record NovedadRequest(decimal? HorasNormales, decimal? HorasFeriados, decimal? HorasExtra);
    private record NovedadResponse(decimal HorasNormales, decimal HorasFeriados, decimal HorasExtra);

    private async Task<Guid> CrearPersonalAsync(HttpClient client, string dniCliente, string dniPersonal)
    {
        var cliente = await client.PostAsJsonAsync(
            "/api/clientes",
            new ClienteRequest(dniCliente, Sexo.Masculino, "Fernández", "José", new DateOnly(1980, 5, 20), "jose@example.com"));
        var clienteId = (await cliente.Content.ReadFromJsonAsync<ClienteResponse>())!.Id;

        var categoria = await client.PostAsJsonAsync("/api/categorias", new CategoriaRequest("Niñera", 10000m, 8000m));
        var categoriaId = (await categoria.Content.ReadFromJsonAsync<CategoriaResponse>())!.Id;

        var personal = await client.PostAsJsonAsync(
            "/api/personal",
            new PersonalRequest(dniPersonal, clienteId, new DateOnly(2022, 3, 1), "Gómez", "Ana", "Calle 123", "1122334455", categoriaId, TipoRetiro.Con, "Buenos Aires", 36m));
        return (await personal.Content.ReadFromJsonAsync<PersonalResponse>())!.Id;
    }

    [Fact]
    public async Task Registrar_novedades_de_un_personal_para_un_mes_las_almacena()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var personalId = await CrearPersonalAsync(client, "30333111", "35222111");

        var response = await client.PutAsJsonAsync(
            $"/api/personal/{personalId}/novedades/2026/7",
            new NovedadRequest(36, 3, 8));

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var consulta = await client.GetFromJsonAsync<NovedadResponse>($"/api/personal/{personalId}/novedades/2026/7");
        consulta!.HorasNormales.Should().Be(36);
        consulta.HorasFeriados.Should().Be(3);
        consulta.HorasExtra.Should().Be(8);
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, 745, 0)]
    [InlineData(0, 0, 1000)]
    public async Task Valor_negativo_o_mayor_a_744_horas_responde_400(decimal normales, decimal feriados, decimal extra)
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var personalId = await CrearPersonalAsync(client, "30333222", "35222222");

        var response = await client.PutAsJsonAsync(
            $"/api/personal/{personalId}/novedades/2026/7",
            new NovedadRequest(normales, feriados, extra));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Modificar_novedades_ya_cargadas_del_mismo_periodo_actualiza_el_registro()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var personalId = await CrearPersonalAsync(client, "30333333", "35222333");
        await client.PutAsJsonAsync($"/api/personal/{personalId}/novedades/2026/7", new NovedadRequest(30, 0, 0));

        var response = await client.PutAsJsonAsync(
            $"/api/personal/{personalId}/novedades/2026/7",
            new NovedadRequest(40, 5, 10));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var consulta = await client.GetFromJsonAsync<NovedadResponse>($"/api/personal/{personalId}/novedades/2026/7");
        consulta!.HorasNormales.Should().Be(40);
        consulta.HorasFeriados.Should().Be(5);
        consulta.HorasExtra.Should().Be(10);
    }
}
