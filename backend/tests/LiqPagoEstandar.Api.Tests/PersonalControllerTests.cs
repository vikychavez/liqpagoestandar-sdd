using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Enums;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class PersonalControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public PersonalControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record ClienteRequest(string Dni, Sexo Sexo, string Apellido, string Nombre, DateOnly FechaNacimiento, string Email);
    private record ClienteResponse(Guid Id);
    private record CategoriaRequest(string Nombre, decimal ValorHoraConRetiro, decimal ValorHoraSinRetiro);
    private record CategoriaResponse(Guid Id);

    private record PersonalRequest(
        string? Dni,
        Guid? ClienteId,
        DateOnly? FechaIngreso,
        string? Apellido,
        string? Nombre,
        string? Direccion,
        string? Telefono,
        Guid? CategoriaId,
        TipoRetiro? TipoRetiro,
        string? Provincia,
        decimal? HorasMensuales);

    private record PersonalResponse(Guid Id, string Dni, Guid ClienteId, Guid CategoriaId, bool Activo, DateOnly FechaIngreso);

    private async Task<(Guid clienteId, Guid categoriaId)> CrearClienteYCategoriaAsync(HttpClient client, string dniCliente)
    {
        var cliente = await client.PostAsJsonAsync(
            "/api/clientes",
            new ClienteRequest(dniCliente, Sexo.Masculino, "Fernández", "José", new DateOnly(1980, 5, 20), "jose@example.com"));
        var clienteCreado = await cliente.Content.ReadFromJsonAsync<ClienteResponse>();

        var categoria = await client.PostAsJsonAsync(
            "/api/categorias",
            new CategoriaRequest("Niñera", 10000m, 8000m));
        var categoriaCreada = await categoria.Content.ReadFromJsonAsync<CategoriaResponse>();

        return (clienteCreado!.Id, categoriaCreada!.Id);
    }

    private static PersonalRequest PersonalValido(Guid clienteId, Guid categoriaId, string dni = "35111222") =>
        new(dni, clienteId, new DateOnly(2022, 3, 1), "Gómez", "Ana", "Calle 123", "1122334455", categoriaId, Domain.Enums.TipoRetiro.Con, "Buenos Aires", 36m);

    [Fact]
    public async Task Alta_de_personal_valido_lo_asocia_a_su_cliente_y_categoria()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222111");

        var response = await client.PostAsJsonAsync("/api/personal", PersonalValido(clienteId, categoriaId));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<PersonalResponse>();
        body!.ClienteId.Should().Be(clienteId);
        body.CategoriaId.Should().Be(categoriaId);
    }

    [Fact]
    public async Task Alta_sin_provincia_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222222");
        var request = PersonalValido(clienteId, categoriaId, "35111333") with { Provincia = null };

        var response = await client.PostAsJsonAsync("/api/personal", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Alta_sin_dni_o_con_dni_duplicado_entre_personal_activo_responde_400()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222333");
        await client.PostAsJsonAsync("/api/personal", PersonalValido(clienteId, categoriaId, "35111444"));

        var response = await client.PostAsJsonAsync("/api/personal", PersonalValido(clienteId, categoriaId, "35111444"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Alta_con_dni_de_personal_dado_de_baja_crea_registro_independiente_con_fecha_de_ingreso_original()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222444");
        var original = PersonalValido(clienteId, categoriaId, "35111555") with { FechaIngreso = new DateOnly(2018, 1, 1) };
        var altaOriginal = await client.PostAsJsonAsync("/api/personal", original);
        var personalOriginal = await altaOriginal.Content.ReadFromJsonAsync<PersonalResponse>();
        await client.DeleteAsync($"/api/personal/{personalOriginal!.Id}");

        var nuevo = PersonalValido(clienteId, categoriaId, "35111555") with { FechaIngreso = new DateOnly(2026, 1, 1) };
        var altaNueva = await client.PostAsJsonAsync("/api/personal", nuevo);

        altaNueva.StatusCode.Should().Be(HttpStatusCode.Created);
        var personalNuevo = await altaNueva.Content.ReadFromJsonAsync<PersonalResponse>();
        personalNuevo!.Id.Should().NotBe(personalOriginal.Id);

        await using var db = _factory.CreateDbContext();
        var conservado = await db.Personal.FindAsync(personalOriginal.Id);
        conservado!.FechaIngreso.Should().Be(new DateOnly(2018, 1, 1));
    }

    [Fact]
    public async Task Baja_logica_excluye_al_personal_de_futuras_generaciones_de_resumen()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222555");
        var alta = await client.PostAsJsonAsync("/api/personal", PersonalValido(clienteId, categoriaId, "35111666"));
        var creado = await alta.Content.ReadFromJsonAsync<PersonalResponse>();

        var baja = await client.DeleteAsync($"/api/personal/{creado!.Id}");
        baja.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var activos = await client.GetFromJsonAsync<List<PersonalResponse>>($"/api/clientes/{clienteId}/personal?activos=true");
        activos!.Should().NotContain(p => p.Id == creado.Id);
    }

    [Fact]
    public async Task Editar_un_personal_existente_actualiza_sus_datos()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (clienteId, categoriaId) = await CrearClienteYCategoriaAsync(client, "30222666");
        var alta = await client.PostAsJsonAsync("/api/personal", PersonalValido(clienteId, categoriaId, "35111777"));
        var creado = await alta.Content.ReadFromJsonAsync<PersonalResponse>();

        var edicion = PersonalValido(clienteId, categoriaId, "35111777") with { Nombre = "Ana Actualizada" };
        var response = await client.PutAsJsonAsync($"/api/personal/{creado!.Id}", edicion);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        await using var db = _factory.CreateDbContext();
        var actualizado = await db.Personal.FindAsync(creado.Id);
        actualizado!.Nombre.Should().Be("Ana Actualizada");
    }
}
