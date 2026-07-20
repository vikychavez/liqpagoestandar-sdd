using System.Diagnostics;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Enums;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

/// <summary>
/// Valida RNF-01 (T096): el resumen de pago de todo el Personal activo del mes se
/// calcula y presenta en menos de 120 s bajo carga nominal, a la escala asumida en
/// research.md §8 (decenas de Clientes, cientos de Personal). Los datos se siembran
/// directo en la base (no vía HTTP) para que el tiempo medido sea el de POST
/// .../generar en sí, no el de la carga de datos previa.
/// </summary>
public class PerformanceTests : IClassFixture<AuthenticatedWebApplicationFactory>
{
    private readonly AuthenticatedWebApplicationFactory _factory;

    public PerformanceTests(AuthenticatedWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Generar_el_resumen_de_500_personal_activo_tarda_menos_de_120_segundos()
    {
        const int cantidadClientes = 50;
        const int personalPorCliente = 10;
        const int anio = 2027;
        const int mes = 1;

        await using (var db = _factory.CreateDbContext())
        {
            var categoria = new Categoria("Niñera", 10000m, 8000m);
            db.Categorias.Add(categoria);

            for (var c = 0; c < cantidadClientes; c++)
            {
                var cliente = new Cliente(
                    $"3000{c:0000}", $"20-3000{c:0000}-1", Sexo.Masculino, "Apellido", "Nombre",
                    new DateOnly(1980, 1, 1), $"cliente{c}@example.com", null, null);
                db.Clientes.Add(cliente);

                for (var p = 0; p < personalPorCliente; p++)
                {
                    var dni = $"4000{c:0000}{p:00}";
                    var personal = new Personal(
                        dni, cliente.Id, new DateOnly(2022, 5, 22), "Apellido", "Nombre",
                        "Dirección", "1122334455", categoria.Id, TipoRetiro.Con, "Buenos Aires", 36m);
                    db.Personal.Add(personal);

                    db.Novedades.Add(new Novedad(personal.Id, anio, mes, 36m, 3m, 8m));
                }
            }

            await db.SaveChangesAsync();
        }

        var client = await _factory.CreateAuthenticatedClientAsync();
        var cronometro = Stopwatch.StartNew();

        var response = await client.PostAsync($"/api/resumenes/{anio}/{mes}/generar", null);

        cronometro.Stop();

        response.EnsureSuccessStatusCode();
        cronometro.Elapsed.Should().BeLessThan(
            TimeSpan.FromSeconds(120),
            "RNF-01 exige generar el resumen de todo el Personal activo del mes en menos de 120s p95");
    }
}
