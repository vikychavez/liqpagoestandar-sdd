using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.ZonasDesfavorables;

public interface IZonaDesfavorableRepository
{
    Task<List<ZonaDesfavorable>> GetActivasAsync();

    Task<ZonaDesfavorable?> FindByIdAsync(Guid id);

    Task<bool> ExisteProvinciaActivaAsync(string provincia);

    void Add(ZonaDesfavorable zona);

    Task SaveChangesAsync();
}
