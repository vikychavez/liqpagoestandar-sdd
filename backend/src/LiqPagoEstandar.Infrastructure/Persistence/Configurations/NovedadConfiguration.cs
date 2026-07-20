using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiqPagoEstandar.Infrastructure.Persistence.Configurations;

public class NovedadConfiguration : IEntityTypeConfiguration<Novedad>
{
    public void Configure(EntityTypeBuilder<Novedad> builder)
    {
        builder.ToTable("Novedades");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.HorasNormales).HasColumnType("decimal(6,2)");
        builder.Property(n => n.HorasFeriados).HasColumnType("decimal(6,2)");
        builder.Property(n => n.HorasExtra).HasColumnType("decimal(6,2)");

        builder.HasIndex(n => new { n.PersonalId, n.Anio, n.Mes }).IsUnique();
    }
}
