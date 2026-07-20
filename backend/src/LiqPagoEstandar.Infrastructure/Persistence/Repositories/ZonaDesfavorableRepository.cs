using LiqPagoEstandar.Application.ZonasDesfavorables;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class ZonaDesfavorableRepository : IZonaDesfavorableRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public ZonaDesfavorableRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ZonaDesfavorable>> GetActivasAsync()
    {
        return _dbContext.ZonasDesfavorables.Where(z => z.Activo).ToListAsync();
    }

    public Task<ZonaDesfavorable?> FindByIdAsync(Guid id)
    {
        return _dbContext.ZonasDesfavorables.SingleOrDefaultAsync(z => z.Id == id);
    }

    public Task<bool> ExisteProvinciaActivaAsync(string provincia)
    {
        return _dbContext.ZonasDesfavorables.AnyAsync(z => z.Provincia == provincia && z.Activo);
    }

    public void Add(ZonaDesfavorable zona)
    {
        _dbContext.ZonasDesfavorables.Add(zona);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
