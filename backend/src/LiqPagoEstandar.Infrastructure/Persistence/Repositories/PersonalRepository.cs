using LiqPagoEstandar.Application.Personal;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class PersonalRepository : IPersonalRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public PersonalRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Domain.Entities.Personal>> GetActivosPorClienteAsync(Guid clienteId)
    {
        return _dbContext.Personal.Where(p => p.ClienteId == clienteId && p.Activo).ToListAsync();
    }

    public Task<List<Domain.Entities.Personal>> GetTodosActivosAsync()
    {
        return _dbContext.Personal.Where(p => p.Activo).ToListAsync();
    }

    public Task<Domain.Entities.Personal?> FindByIdAsync(Guid id)
    {
        return _dbContext.Personal.SingleOrDefaultAsync(p => p.Id == id);
    }

    public Task<bool> ExisteDniEntreActivosAsync(string dni)
    {
        return _dbContext.Personal.AnyAsync(p => p.Dni == dni && p.Activo);
    }

    public void Add(Domain.Entities.Personal personal)
    {
        _dbContext.Personal.Add(personal);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
