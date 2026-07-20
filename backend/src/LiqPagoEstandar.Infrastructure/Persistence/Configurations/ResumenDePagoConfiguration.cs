using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiqPagoEstandar.Infrastructure.Persistence.Configurations;

public class ResumenDePagoConfiguration : IEntityTypeConfiguration<ResumenDePago>
{
    public void Configure(EntityTypeBuilder<ResumenDePago> builder)
    {
        builder.ToTable("ResumenesDePago");
        builder.HasKey(r => r.Id);

        foreach (var propertyName in new[]
        {
            nameof(ResumenDePago.SueldoBasicoNormal), nameof(ResumenDePago.TotalHorasNormales),
            nameof(ResumenDePago.Antiguedad), nameof(ResumenDePago.ZonaDesfavorable),
            nameof(ResumenDePago.HorasExtraItem), nameof(ResumenDePago.Feriados), nameof(ResumenDePago.TotalAPagar)
        })
        {
            builder.Property(propertyName).HasColumnType("decimal(18,2)");
        }

        builder.HasIndex(r => new { r.PersonalId, r.Anio, r.Mes }).IsUnique();
    }
}
