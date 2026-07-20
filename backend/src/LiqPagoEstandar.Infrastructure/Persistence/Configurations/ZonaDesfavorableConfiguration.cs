using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiqPagoEstandar.Infrastructure.Persistence.Configurations;

public class ZonaDesfavorableConfiguration : IEntityTypeConfiguration<ZonaDesfavorable>
{
    public void Configure(EntityTypeBuilder<ZonaDesfavorable> builder)
    {
        builder.ToTable("ZonasDesfavorables");
        builder.HasKey(z => z.Id);

        builder.Property(z => z.Provincia).IsRequired().HasMaxLength(100);
    }
}
