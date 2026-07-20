using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Clientes;

public interface IClienteRepository
{
    Task<List<Cliente>> GetActivosAsync();

    Task<Cliente?> FindByIdAsync(Guid id);

    Task<bool> ExisteDniEntreActivosAsync(string dni);

    void Add(Cliente cliente);

    Task SaveChangesAsync();
}
