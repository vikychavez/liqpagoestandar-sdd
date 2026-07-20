using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.ZonasDesfavorables;

/// <summary>
/// Orquesta el alta, edición y baja de provincias en Zona Desfavorable (RF-013 a
/// RF-015, FR-020).
/// </summary>
public class ZonaDesfavorableService
{
    private readonly IZonaDesfavorableRepository _repository;

    public ZonaDesfavorableService(IZonaDesfavorableRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ZonaDesfavorable>> GetActivasAsync() => _repository.GetActivasAsync();

    public async Task<ZonaDesfavorable> AltaAsync(ZonaDesfavorableRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Provincia))
        {
            throw new ValidationException("La provincia es obligatoria", nameof(request.Provincia));
        }

        if (await _repository.ExisteProvinciaActivaAsync(request.Provincia))
        {
            throw new ValidationException("La provincia ya está activa en Zona Desfavorable", nameof(request.Provincia));
        }

        var zona = new ZonaDesfavorable(request.Provincia);
        _repository.Add(zona);
        await _repository.SaveChangesAsync();
        return zona;
    }

    public async Task<ZonaDesfavorable> EditarAsync(Guid id, ZonaDesfavorableRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Provincia))
        {
            throw new ValidationException("La provincia es obligatoria", nameof(request.Provincia));
        }

        var zona = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Zona desfavorable no encontrada");

        zona.ActualizarNombre(request.Provincia);
        await _repository.SaveChangesAsync();
        return zona;
    }

    public async Task BajaAsync(Guid id)
    {
        var zona = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Zona desfavorable no encontrada");

        zona.DarDeBaja();
        await _repository.SaveChangesAsync();
    }
}
