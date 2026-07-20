namespace LiqPagoEstandar.Application.Personal;

public interface IPersonalRepository
{
    Task<List<Domain.Entities.Personal>> GetActivosPorClienteAsync(Guid clienteId);

    Task<List<Domain.Entities.Personal>> GetTodosActivosAsync();

    Task<Domain.Entities.Personal?> FindByIdAsync(Guid id);

    Task<bool> ExisteDniEntreActivosAsync(string dni);

    void Add(Domain.Entities.Personal personal);

    Task SaveChangesAsync();
}
