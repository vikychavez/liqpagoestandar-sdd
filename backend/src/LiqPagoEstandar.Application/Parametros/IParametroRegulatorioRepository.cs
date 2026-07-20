using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Parametros;

public interface IParametroRegulatorioRepository
{
    Task<ParametroRegulatorio> GetVigenteAsync();

    Task<List<ParametroRegulatorio>> GetHistorialAsync();

    void Add(ParametroRegulatorio parametro);

    Task SaveChangesAsync();
}
