using LiqPagoEstandar.Application.Personal;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
public class PersonalController : ControllerBase
{
    private readonly PersonalService _personalService;

    public PersonalController(PersonalService personalService)
    {
        _personalService = personalService;
    }

    [HttpGet("api/clientes/{clienteId:guid}/personal")]
    public async Task<ActionResult<IEnumerable<PersonalResponse>>> GetActivosPorCliente(
        Guid clienteId, [FromQuery] bool activos = true)
    {
        var personal = await _personalService.GetActivosPorClienteAsync(clienteId);
        return Ok(personal.Select(ToResponse));
    }

    [HttpPost("api/personal")]
    public async Task<ActionResult<PersonalResponse>> Post(PersonalRequest request)
    {
        var personal = await _personalService.AltaAsync(request);
        return CreatedAtAction(
            nameof(GetActivosPorCliente),
            new { clienteId = personal.ClienteId },
            ToResponse(personal));
    }

    [HttpPut("api/personal/{id:guid}")]
    public async Task<ActionResult<PersonalResponse>> Put(Guid id, PersonalRequest request)
    {
        var personal = await _personalService.EditarAsync(id, request);
        return Ok(ToResponse(personal));
    }

    [HttpDelete("api/personal/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _personalService.BajaAsync(id);
        return NoContent();
    }

    private static PersonalResponse ToResponse(Domain.Entities.Personal personal) => new(
        personal.Id,
        personal.Dni,
        personal.ClienteId,
        personal.FechaIngreso,
        personal.Apellido,
        personal.Nombre,
        personal.Direccion,
        personal.Telefono,
        personal.CategoriaId,
        personal.TipoRetiro,
        personal.Provincia,
        personal.HorasMensuales,
        personal.Activo);
}
