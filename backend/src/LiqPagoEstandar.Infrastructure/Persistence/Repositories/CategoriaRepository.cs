using LiqPagoEstandar.Application.Categorias;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public CategoriaRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Categoria>> GetActivasAsync()
    {
        return _dbContext.Categorias.Where(c => c.Activo).ToListAsync();
    }

    public Task<Categoria?> FindByIdAsync(Guid id)
    {
        return _dbContext.Categorias.SingleOrDefaultAsync(c => c.Id == id);
    }

    public void Add(Categoria categoria)
    {
        _dbContext.Categorias.Add(categoria);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
