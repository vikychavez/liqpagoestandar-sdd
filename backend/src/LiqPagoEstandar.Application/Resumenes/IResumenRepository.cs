using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Resumenes;

public interface IResumenRepository
{
    Task<List<ResumenDePago>> GetPorPeriodoAsync(int anio, int mes);

    /// <summary>Borra las filas existentes de un período antes de regenerarlo (RF-031,
    /// Edge Cases del spec: "regenerarlo reemplaza el resumen anterior de ese período").</summary>
    Task EliminarPorPeriodoAsync(int anio, int mes);

    void AddRange(IEnumerable<ResumenDePago> resumenes);

    Task SaveChangesAsync();
}
