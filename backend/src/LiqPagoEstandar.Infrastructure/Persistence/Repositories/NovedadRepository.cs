using LiqPagoEstandar.Application.Novedades;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class NovedadRepository : INovedadRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public NovedadRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Novedad?> FindAsync(Guid personalId, int anio, int mes)
    {
        return _dbContext.Novedades.SingleOrDefaultAsync(
            n => n.PersonalId == personalId && n.Anio == anio && n.Mes == mes);
    }

    public void Add(Novedad novedad)
    {
        _dbContext.Novedades.Add(novedad);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
