using LiqPagoEstandar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiqPagoEstandar.Infrastructure.Persistence.Configurations;

public class PersonalConfiguration : IEntityTypeConfiguration<Personal>
{
    public void Configure(EntityTypeBuilder<Personal> builder)
    {
        builder.ToTable("Personal");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Dni).IsRequired().HasMaxLength(20);
        builder.Property(p => p.Apellido).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Direccion).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Telefono).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Provincia).IsRequired().HasMaxLength(100);
        builder.Property(p => p.HorasMensuales).HasColumnType("decimal(6,2)");
    }
}
