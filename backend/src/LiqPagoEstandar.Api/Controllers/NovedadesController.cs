using LiqPagoEstandar.Application.Novedades;
using LiqPagoEstandar.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
public class NovedadesController : ControllerBase
{
    private readonly NovedadService _novedadService;

    public NovedadesController(NovedadService novedadService)
    {
        _novedadService = novedadService;
    }

    [HttpGet("api/personal/{personalId:guid}/novedades/{anio:int}/{mes:int}")]
    public async Task<ActionResult<NovedadResponse>> Get(Guid personalId, int anio, int mes)
    {
        var novedad = await _novedadService.GetAsync(personalId, anio, mes);
        if (novedad is null)
        {
            throw new NotFoundException("No hay novedades cargadas para ese período");
        }

        return Ok(ToResponse(novedad));
    }

    [HttpPut("api/personal/{personalId:guid}/novedades/{anio:int}/{mes:int}")]
    public async Task<ActionResult<NovedadResponse>> Put(Guid personalId, int anio, int mes, NovedadRequest request)
    {
        var novedad = await _novedadService.GuardarAsync(personalId, anio, mes, request);
        return Ok(ToResponse(novedad));
    }

    private static NovedadResponse ToResponse(Domain.Entities.Novedad novedad) => new(
        novedad.PersonalId, novedad.Anio, novedad.Mes, novedad.HorasNormales, novedad.HorasFeriados, novedad.HorasExtra);
}
