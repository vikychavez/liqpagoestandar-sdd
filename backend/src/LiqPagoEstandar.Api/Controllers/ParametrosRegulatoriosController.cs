using System.Security.Claims;
using LiqPagoEstandar.Application.Parametros;
using LiqPagoEstandar.Infrastructure.Auth;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/parametros-regulatorios")]
public class ParametrosRegulatoriosController : ControllerBase
{
    private readonly ParametroRegulatorioService _parametroService;

    public ParametrosRegulatoriosController(ParametroRegulatorioService parametroService)
    {
        _parametroService = parametroService;
    }

    [HttpGet]
    public async Task<ActionResult<ParametrosResponse>> Get()
    {
        return Ok(await _parametroService.GetAsync());
    }

    [HttpPut]
    public async Task<ActionResult<ParametroVigenteDto>> Put(ParametroRegulatorioRequest request)
    {
        var usuarioId = Guid.Parse(User.FindFirstValue(JwtTokenService.ClaimUsuarioId)!);
        var vigente = await _parametroService.ActualizarAsync(request, usuarioId);
        return Ok(vigente);
    }
}
