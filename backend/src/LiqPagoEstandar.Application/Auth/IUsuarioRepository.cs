using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Auth;

public interface IUsuarioRepository
{
    Task<Usuario?> FindByUsernameAsync(string nombreUsuario);

    Task<Usuario?> FindByIdAsync(Guid id);

    Task SaveChangesAsync();
}
