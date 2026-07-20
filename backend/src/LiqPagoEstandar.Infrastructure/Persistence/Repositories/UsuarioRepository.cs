using LiqPagoEstandar.Application.Auth;
using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly LiqPagoDbContext _dbContext;

    public UsuarioRepository(LiqPagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Usuario?> FindByUsernameAsync(string nombreUsuario)
    {
        return _dbContext.Usuarios.SingleOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }

    public Task<Usuario?> FindByIdAsync(Guid id)
    {
        return _dbContext.Usuarios.SingleOrDefaultAsync(u => u.Id == id);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
