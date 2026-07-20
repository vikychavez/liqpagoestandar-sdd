using System.Linq;
using LiqPagoEstandar.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LiqPagoEstandar.Api.Tests.Infrastructure;

/// <summary>
/// Reemplaza el DbContext de SQL Server por una base InMemory aislada por instancia
/// de fixture, para que cada clase de test de integración tenga su propia base.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public string DbName { get; } = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Clave de firma solo para tests (no es un secreto real; en dev/prod se
        // provee vía backend/.env, nunca hardcodeada — Principio IV).
        builder.UseSetting("Jwt:SigningKey", "test-only-signing-key-32-characters-minimum");
        builder.UseSetting("Jwt:SessionInactivityHours", "24");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<LiqPagoDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<LiqPagoDbContext>(options => options.UseInMemoryDatabase(DbName));
        });
    }

    public LiqPagoDbContext CreateDbContext()
    {
        var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<LiqPagoDbContext>();
    }
}
