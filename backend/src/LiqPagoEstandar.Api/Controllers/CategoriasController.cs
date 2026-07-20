using LiqPagoEstandar.Application.Categorias;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _categoriaService;

    public CategoriasController(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> GetActivas([FromQuery] bool activas = true)
    {
        var categorias = await _categoriaService.GetActivasAsync();
        return Ok(categorias.Select(ToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaResponse>> Post(CategoriaRequest request)
    {
        var categoria = await _categoriaService.AltaAsync(request);
        return CreatedAtAction(nameof(GetActivas), new { id = categoria.Id }, ToResponse(categoria));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CategoriaResponse>> Put(Guid id, CategoriaRequest request)
    {
        var categoria = await _categoriaService.EditarAsync(id, request);
        return Ok(ToResponse(categoria));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _categoriaService.BajaAsync(id);
        return NoContent();
    }

    private static CategoriaResponse ToResponse(Categoria categoria) => new(
        categoria.Id,
        categoria.Nombre,
        categoria.ValorHoraConRetiro,
        categoria.ValorHoraSinRetiro,
        categoria.Activo);
}
