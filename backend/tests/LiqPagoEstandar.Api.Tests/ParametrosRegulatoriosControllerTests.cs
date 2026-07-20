using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class ParametrosRegulatoriosControllerTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public ParametrosRegulatoriosControllerTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private record ParametroRequest(
        decimal PorcentajeZonaDesfavorable, decimal PorcentajeAntiguedad,
        decimal MultiplicadorHorasExtra, decimal MultiplicadorFeriados);

    private record ParametroVigenteDto(
        decimal PorcentajeZonaDesfavorable, decimal PorcentajeAntiguedad,
        decimal MultiplicadorHorasExtra, decimal MultiplicadorFeriados,
        string ModificadoPor, DateTimeOffset ModificadoEn);

    private record ParametrosResponse(ParametroVigenteDto Vigente, List<ParametroVigenteDto> Historial);

    [Fact]
    public async Task Modificar_un_parametro_regulatorio_registra_usuario_y_fecha_hora_del_cambio()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PutAsJsonAsync(
            "/api/parametros-regulatorios",
            new ParametroRequest(0.35m, 0.015m, 1.6m, 2.5m));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ParametroVigenteDto>();
        body!.ModificadoPor.Should().Be("test-user");
        body.ModificadoEn.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        body.PorcentajeZonaDesfavorable.Should().Be(0.35m);
    }

    [Fact]
    public async Task Get_retorna_los_valores_vigentes_y_el_historial_de_cambios()
    {
        var client = await _factory.CreateAuthenticatedClientAsync();
        await client.PutAsJsonAsync("/api/parametros-regulatorios", new ParametroRequest(0.40m, 0.02m, 1.7m, 2.2m));

        var response = await client.GetAsync("/api/parametros-regulatorios");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ParametrosResponse>();
        body!.Vigente.PorcentajeZonaDesfavorable.Should().Be(0.40m);
        body.Historial.Should().NotBeEmpty();
        body.Historial.Should().Contain(h => h.PorcentajeZonaDesfavorable == 0.40m);
    }
}
