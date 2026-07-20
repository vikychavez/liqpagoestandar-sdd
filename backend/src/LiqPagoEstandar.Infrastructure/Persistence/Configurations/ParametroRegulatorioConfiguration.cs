using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiqPagoEstandar.Infrastructure.Persistence.Configurations;

public class ParametroRegulatorioConfiguration : IEntityTypeConfiguration<ParametroRegulatorio>
{
    // Fila inicial sembrada por la migración con los valores default documentados en
    // las Assumptions del spec (31% zona desfavorable, 1% antigüedad, ×1,50 horas
    // extra, ×2 feriados), vigentes hasta que un usuario los modifique (T067).
    private static readonly Guid SeedId = new("00000000-0000-0000-0000-000000000001");
    private static readonly DateTimeOffset SeedFecha = new(2026, 7, 20, 0, 0, 0, TimeSpan.Zero);

    public void Configure(EntityTypeBuilder<ParametroRegulatorio> builder)
    {
        builder.ToTable("ParametrosRegulatorios");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PorcentajeZonaDesfavorable).HasColumnType("decimal(9,4)");
        builder.Property(p => p.PorcentajeAntiguedad).HasColumnType("decimal(9,4)");
        builder.Property(p => p.MultiplicadorHorasExtra).HasColumnType("decimal(9,4)");
        builder.Property(p => p.MultiplicadorFeriados).HasColumnType("decimal(9,4)");

        builder.HasData(new
        {
            Id = SeedId,
            PorcentajeZonaDesfavorable = 0.31m,
            PorcentajeAntiguedad = 0.01m,
            MultiplicadorHorasExtra = 1.50m,
            MultiplicadorFeriados = 2m,
            ModificadoPorUsuarioId = ParametroRegulatorio.UsuarioSistema,
            ModificadoEn = SeedFecha
        });
    }
}
