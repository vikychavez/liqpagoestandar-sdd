using LiqPagoEstandar.Application.Clientes;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public ClienteRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Cliente>> GetActivosAsync()
    {
        return _dbContext.Clientes.Where(c => c.Activo).ToListAsync();
    }

    public Task<Cliente?> FindByIdAsync(Guid id)
    {
        return _dbContext.Clientes.SingleOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> ExisteDniEntreActivosAsync(string dni)
    {
        return _dbContext.Clientes.AnyAsync(c => c.Dni == dni && c.Activo);
    }

    public void Add(Cliente cliente)
    {
        _dbContext.Clientes.Add(cliente);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
