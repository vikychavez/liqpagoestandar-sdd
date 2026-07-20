using LiqPagoEstandar.Application.Resumenes;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/resumenes")]
public class ResumenesController : ControllerBase
{
    private readonly ResumenService _resumenService;

    public ResumenesController(ResumenService resumenService)
    {
        _resumenService = resumenService;
    }

    [HttpPost("{anio:int}/{mes:int}/generar")]
    public async Task<ActionResult<IEnumerable<ResumenDePagoResponse>>> Generar(int anio, int mes)
    {
        return Ok(await _resumenService.GenerarAsync(anio, mes));
    }

    [HttpGet("{anio:int}/{mes:int}")]
    public async Task<ActionResult<IEnumerable<ResumenDePagoResponse>>> Get(int anio, int mes)
    {
        return Ok(await _resumenService.GetPorPeriodoAsync(anio, mes));
    }

    [HttpGet("{anio:int}/{mes:int}/{personalId:guid}/pdf")]
    public async Task<IActionResult> GetPdf(int anio, int mes, Guid personalId)
    {
        var pdf = await _resumenService.GetPdfAsync(anio, mes, personalId);
        return File(pdf.Contenido, "application/pdf", pdf.NombreArchivo);
    }
}
