using LiqPagoEstandar.Application.Clientes;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _clienteService;

    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponse>>> GetActivos([FromQuery] bool activos = true)
    {
        var clientes = await _clienteService.GetActivosAsync();
        return Ok(clientes.Select(ToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Post(ClienteRequest request)
    {
        var cliente = await _clienteService.AltaAsync(request);
        return CreatedAtAction(nameof(GetActivos), new { id = cliente.Id }, ToResponse(cliente));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ClienteResponse>> Put(Guid id, ClienteRequest request)
    {
        var cliente = await _clienteService.EditarAsync(id, request);
        return Ok(ToResponse(cliente));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _clienteService.BajaAsync(id);
        return NoContent();
    }

    private static ClienteResponse ToResponse(Cliente cliente) => new(
        cliente.Id,
        cliente.Dni,
        cliente.Cuit,
        cliente.Sexo,
        cliente.Apellido,
        cliente.Nombre,
        cliente.FechaNacimiento,
        cliente.Email,
        cliente.Telefono,
        cliente.Direccion,
        cliente.Activo);
}
