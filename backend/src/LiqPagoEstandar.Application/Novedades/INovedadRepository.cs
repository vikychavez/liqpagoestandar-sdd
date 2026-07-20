using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Novedades;

public interface INovedadRepository
{
    Task<Novedad?> FindAsync(Guid personalId, int anio, int mes);

    void Add(Novedad novedad);

    Task SaveChangesAsync();
}
