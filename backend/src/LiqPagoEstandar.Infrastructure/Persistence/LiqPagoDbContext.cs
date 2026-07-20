using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPagoEstandar.Infrastructure.Persistence;

public class LiqPagoDbContext : DbContext
{
    public LiqPagoDbContext(DbContextOptions<LiqPagoDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Personal> Personal => Set<Personal>();
    public DbSet<Novedad> Novedades => Set<Novedad>();
    public DbSet<ZonaDesfavorable> ZonasDesfavorables => Set<ZonaDesfavorable>();
    public DbSet<ParametroRegulatorio> ParametrosRegulatorios => Set<ParametroRegulatorio>();
    public DbSet<ResumenDePago> ResumenesDePago => Set<ResumenDePago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cada historia de usuario registra sus propias entidades y configuraciones
        // de EF Core aca a medida que se implementan (T016, T029, T038, T047, T054,
        // T061, T067, T081), en lugar de precrearlas todas en la fase Foundational.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LiqPagoDbContext).Assembly);
    }
}
