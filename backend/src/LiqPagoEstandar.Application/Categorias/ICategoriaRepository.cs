using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Categorias;

public interface ICategoriaRepository
{
    Task<List<Categoria>> GetActivasAsync();

    Task<Categoria?> FindByIdAsync(Guid id);

    void Add(Categoria categoria);

    Task SaveChangesAsync();
}
