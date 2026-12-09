using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Numero)
            .IsRequired()
            .HasMaxLength(20);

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
            .OnDelete(DeleteBehavior.Restrict);
    }
}