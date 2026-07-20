using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Enums;
using UglyToad.PdfPig;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class ResumenesControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public ResumenesControllerTests(AuthenticatedWebApplicationFactory factory)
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
    private record NovedadRequest(decimal HorasNormales, decimal HorasFeriados, decimal HorasExtra);
    private record ZonaRequest(string Provincia);
    private record ParametroRequest(
        decimal PorcentajeZonaDesfavorable, decimal PorcentajeAntiguedad,
        decimal MultiplicadorHorasExtra, decimal MultiplicadorFeriados);

    private record ResumenResponse(
        Guid PersonalId, int Anio, int Mes, decimal SueldoBasicoNormal, decimal TotalHorasNormales,
        decimal Antiguedad, decimal ZonaDesfavorable, decimal HorasExtraItem, decimal Feriados, decimal TotalAPagar);

    /// <summary>
    /// Reproduce el caso numérico canónico de spec.md / quickstart.md: 36 horas
    /// mensuales, categoría 10.000/8.000, 4 años de antigüedad, provincia en Zona
    /// Desfavorable, 36 horas normales + 3 feriados + 8 extra -> total 670.464.
    /// </summary>
    private async Task<(Guid personalId, Guid clienteId)> CrearCasoCanonicoAsync(
        HttpClient client, string dniCliente, string dniPersonal, string provincia, int anio, int mes)
    {
        var cliente = await client.PostAsJsonAsync(
            "/api/clientes",
            new ClienteRequest(dniCliente, Sexo.Masculino, "Fernández", "José", new DateOnly(1980, 5, 20), "jose@example.com"));
        var clienteId = (await cliente.Content.ReadFromJsonAsync<ClienteResponse>())!.Id;

        var categoria = await client.PostAsJsonAsync("/api/categorias", new CategoriaRequest("Niñera", 10000m, 8000m));
        var categoriaId = (await categoria.Content.ReadFromJsonAsync<CategoriaResponse>())!.Id;

        await client.PostAsJsonAsync("/api/zonas-desfavorables", new ZonaRequest(provincia));

        var personal = await client.PostAsJsonAsync(
            "/api/personal",
            new PersonalRequest(
                dniPersonal, clienteId, new DateOnly(2022, 5, 22), "Gómez", "Ana",
                "Calle 123", "1122334455", categoriaId, TipoRetiro.Con, provincia, 36m));
        var personalId = (await personal.Content.ReadFromJsonAsync<PersonalResponse>())!.Id;

        await client.PutAsJsonAsync($"/api/personal/{personalId}/novedades/{anio}/{mes}", new NovedadRequest(36, 3, 8));

        return (personalId, clienteId);
    }

    [Fact]
    public async Task Generar_el_resumen_excluye_al_personal_inactivo()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444111", "35444111", "Chaco", 2026, 8);
        await client.DeleteAsync($"/api/personal/{personalId}");

        var response = await client.PostAsync("/api/resumenes/2026/8/generar", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<ResumenResponse>>();
        body!.Should().NotContain(r => r.PersonalId == personalId);
    }

    [Fact]
    public async Task El_caso_numerico_canonico_calcula_todos_los_items_correctamente()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        // Fija explícitamente los parámetros default: otro test de esta misma clase
        // modifica el ParametroRegulatorio vigente (estado global, no por período), y
        // el orden de ejecución de xUnit no está garantizado.
        await client.PutAsJsonAsync("/api/parametros-regulatorios", new ParametroRequest(0.31m, 0.01m, 1.50m, 2m));
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444222", "35444222", "Formosa", 2026, 5);

        var response = await client.PostAsync("/api/resumenes/2026/5/generar", null);

        var body = await response.Content.ReadFromJsonAsync<List<ResumenResponse>>();
        var resumen = body!.Single(r => r.PersonalId == personalId);
        resumen.SueldoBasicoNormal.Should().Be(360000m);
        resumen.TotalHorasNormales.Should().Be(360000m);
        resumen.Antiguedad.Should().Be(14400m);
        resumen.ZonaDesfavorable.Should().Be(116064m);
        resumen.HorasExtraItem.Should().Be(120000m);
        resumen.Feriados.Should().Be(60000m);
        resumen.TotalAPagar.Should().Be(670464m);
    }

    [Fact]
    public async Task Regenerar_el_resumen_de_un_periodo_reemplaza_el_anterior()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444333", "35444333", "Misiones", 2026, 6);
        await client.PostAsync("/api/resumenes/2026/6/generar", null);

        await client.PutAsJsonAsync($"/api/personal/{personalId}/novedades/2026/6", new NovedadRequest(36, 0, 0));
        await client.PostAsync("/api/resumenes/2026/6/generar", null);

        var response = await client.GetAsync("/api/resumenes/2026/6");
        var body = await response.Content.ReadFromJsonAsync<List<ResumenResponse>>();
        body!.Count(r => r.PersonalId == personalId).Should().Be(1);
        body!.Single(r => r.PersonalId == personalId).Feriados.Should().Be(0m);
    }

    [Fact]
    public async Task Un_cambio_de_parametro_regulatorio_no_afecta_retroactivamente_un_resumen_ya_generado()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444444", "35444444", "Jujuy", 2026, 9);
        await client.PostAsync("/api/resumenes/2026/9/generar", null);

        var antes = await client.GetFromJsonAsync<List<ResumenResponse>>("/api/resumenes/2026/9");
        antes!.Single(r => r.PersonalId == personalId).ZonaDesfavorable.Should().Be(116064m);

        await client.PutAsJsonAsync("/api/parametros-regulatorios", new ParametroRequest(0.35m, 0.01m, 1.50m, 2m));

        var sinRegenerar = await client.GetFromJsonAsync<List<ResumenResponse>>("/api/resumenes/2026/9");
        sinRegenerar!.Single(r => r.PersonalId == personalId).ZonaDesfavorable.Should().Be(116064m, "no debe recalcularse retroactivamente (SC-007)");

        await client.PostAsync("/api/resumenes/2026/9/generar", null);
        var regenerado = await client.GetFromJsonAsync<List<ResumenResponse>>("/api/resumenes/2026/9");
        regenerado!.Single(r => r.PersonalId == personalId).ZonaDesfavorable.Should().Be((360000m + 14400m) * 0.35m);
    }

    [Fact]
    public async Task El_pdf_incluye_encabezado_detalle_y_nombre_de_archivo_correctos()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        // Ver comentario en El_caso_numerico_canonico_calcula_todos_los_items_correctamente.
        await client.PutAsJsonAsync("/api/parametros-regulatorios", new ParametroRequest(0.31m, 0.01m, 1.50m, 2m));
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444555", "35444555", "Chaco", 2026, 10);
        await client.PostAsync("/api/resumenes/2026/10/generar", null);

        var response = await client.GetAsync($"/api/resumenes/2026/10/{personalId}/pdf");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/pdf");
        var fileName = response.Content.Headers.ContentDisposition!.FileNameStar
            ?? response.Content.Headers.ContentDisposition!.FileName;
        fileName.Should().Contain("Ana").And.Contain("10").And.Contain("2026");

        var bytes = await response.Content.ReadAsByteArrayAsync();
        using var pdf = PdfDocument.Open(bytes);
        var texto = string.Join(" ", pdf.GetPages().Select(p => p.Text));
        texto.Should().Contain("Ana");
        texto.Should().Contain("35444555");
        texto.Should().Contain("Niñera");
        texto.Should().Contain("10000");
        texto.Should().Contain("670464");
    }

    [Fact]
    public async Task Get_del_resumen_ya_generado_y_aun_no_enviado_lo_devuelve_sin_regenerarlo()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        var (personalId, _) = await CrearCasoCanonicoAsync(client, "30444666", "35444666", "Chaco", 2026, 11);
        await client.PostAsync("/api/resumenes/2026/11/generar", null);

        var response = await client.GetAsync("/api/resumenes/2026/11");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<ResumenResponse>>();
        body!.Should().Contain(r => r.PersonalId == personalId);
    }
}
