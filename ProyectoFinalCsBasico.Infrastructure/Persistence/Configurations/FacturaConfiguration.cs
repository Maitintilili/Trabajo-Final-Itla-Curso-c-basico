using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Infrastructure.Persistence.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Numero)
            .IsRequired();

        // Asegura que el número de factura sea único en la base de datos
        builder.HasIndex(f => f.Numero)
            .IsUnique();

        builder.Property(f => f.Fecha)
            .IsRequired();

        builder.Property(f => f.Total)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Relación 1 a 1 con Venta
        builder.HasOne(f => f.Venta)
            .WithOne(v => v.Factura)
            .HasForeignKey<Factura>(f => f.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}