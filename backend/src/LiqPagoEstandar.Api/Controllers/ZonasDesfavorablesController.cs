using LiqPagoEstandar.Application.ZonasDesfavorables;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/zonas-desfavorables")]
public class ZonasDesfavorablesController : ControllerBase
{
    private readonly ZonaDesfavorableService _zonaDesfavorableService;

    public ZonasDesfavorablesController(ZonaDesfavorableService zonaDesfavorableService)
    {
        _zonaDesfavorableService = zonaDesfavorableService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ZonaDesfavorableResponse>>> GetActivas([FromQuery] bool activas = true)
    {
        var zonas = await _zonaDesfavorableService.GetActivasAsync();
        return Ok(zonas.Select(ToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<ZonaDesfavorableResponse>> Post(ZonaDesfavorableRequest request)
    {
        var zona = await _zonaDesfavorableService.AltaAsync(request);
        return CreatedAtAction(nameof(GetActivas), new { id = zona.Id }, ToResponse(zona));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ZonaDesfavorableResponse>> Put(Guid id, ZonaDesfavorableRequest request)
    {
        var zona = await _zonaDesfavorableService.EditarAsync(id, request);
        return Ok(ToResponse(zona));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _zonaDesfavorableService.BajaAsync(id);
        return NoContent();
    }

    private static ZonaDesfavorableResponse ToResponse(ZonaDesfavorable zona) => new(zona.Id, zona.Provincia, zona.Activo);
}
