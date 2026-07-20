using LiqPagoEstandar.Application.Resumenes;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class ResumenRepository : IResumenRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public ResumenRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ResumenDePago>> GetPorPeriodoAsync(int anio, int mes)
    {
        return _dbContext.ResumenesDePago.Where(r => r.Anio == anio && r.Mes == mes).ToListAsync();
    }

    public async Task EliminarPorPeriodoAsync(int anio, int mes)
    {
        var existentes = await _dbContext.ResumenesDePago.Where(r => r.Anio == anio && r.Mes == mes).ToListAsync();
        _dbContext.ResumenesDePago.RemoveRange(existentes);
    }

    public void AddRange(IEnumerable<ResumenDePago> resumenes)
    {
        _dbContext.ResumenesDePago.AddRange(resumenes);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
