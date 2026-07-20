using LiqPagoEstandar.Application.Parametros;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class ParametroRegulatorioRepository : IParametroRegulatorioRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public ParametroRegulatorioRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ParametroRegulatorio> GetVigenteAsync()
    {
        return await _dbContext.ParametrosRegulatorios
            .OrderByDescending(p => p.ModificadoEn)
            .FirstAsync();
    }

    public Task<List<ParametroRegulatorio>> GetHistorialAsync()
    {
        return _dbContext.ParametrosRegulatorios
            .OrderByDescending(p => p.ModificadoEn)
            .ToListAsync();
    }

    public void Add(ParametroRegulatorio parametro)
    {
        _dbContext.ParametrosRegulatorios.Add(parametro);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
