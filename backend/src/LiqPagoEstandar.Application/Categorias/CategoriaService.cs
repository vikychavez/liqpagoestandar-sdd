using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.Categorias;

/// <summary>
/// Orquesta el alta, edición y baja de Categorías (RF-011 a RF-014).
/// </summary>
public class CategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Categoria>> GetActivasAsync() => _repository.GetActivasAsync();

    public async Task<Categoria> AltaAsync(CategoriaRequest request)
    {
        ValidarCamposObligatorios(request);

        var categoria = new Categoria(request.Nombre!, request.ValorHoraConRetiro!.Value, request.ValorHoraSinRetiro!.Value);
        _repository.Add(categoria);
        await _repository.SaveChangesAsync();
        return categoria;
    }

    public async Task<Categoria> EditarAsync(Guid id, CategoriaRequest request)
    {
        ValidarCamposObligatorios(request);

        var categoria = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Categoría no encontrada");

        categoria.ActualizarValores(request.Nombre!, request.ValorHoraConRetiro!.Value, request.ValorHoraSinRetiro!.Value);
        await _repository.SaveChangesAsync();
        return categoria;
    }

    public async Task BajaAsync(Guid id)
    {
        var categoria = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Categoría no encontrada");

        categoria.DarDeBaja();
        await _repository.SaveChangesAsync();
    }

    private static void ValidarCamposObligatorios(CategoriaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            throw new ValidationException("El nombre es obligatorio", nameof(request.Nombre));
        }

        if (request.ValorHoraConRetiro is null)
        {
            throw new ValidationException("El valor hora con retiro es obligatorio", nameof(request.ValorHoraConRetiro));
        }

        if (request.ValorHoraSinRetiro is null)
        {
            throw new ValidationException("El valor hora sin retiro es obligatorio", nameof(request.ValorHoraSinRetiro));
        }
    }
}
