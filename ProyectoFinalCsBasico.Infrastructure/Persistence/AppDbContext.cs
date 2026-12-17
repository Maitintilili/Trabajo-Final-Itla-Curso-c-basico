using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(categoria => categoria.Id);

            entity.Property(categoria => categoria.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(categoria => categoria.Descripcion)
                .HasMaxLength(250);

            entity.HasMany(categoria => categoria.Producto)
                .WithOne(producto => producto.Categoria)
                .HasForeignKey(producto => producto.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Producto>()
            .Property(producto => producto.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(cliente => cliente.Nombre).IsRequired().HasMaxLength(120);
            entity.Property(cliente => cliente.Cedula).IsRequired().HasMaxLength(20);
            entity.Property(cliente => cliente.Telefono).HasMaxLength(20);
            entity.Property(cliente => cliente.Correo).HasMaxLength(120);
            entity.HasMany(cliente => cliente.Ventas)
                .WithOne(venta => venta.Cliente)
                .HasForeignKey(venta => venta.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.Property(venta => venta.Total).HasPrecision(18, 2);
            entity.HasMany(venta => venta.DetalleVentas)
                .WithOne(detalle => detalle.Venta)
                .HasForeignKey(detalle => detalle.VentasId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.Property(detalle => detalle.PrecioUnitario).HasPrecision(18, 2);
            entity.Property(detalle => detalle.Subtotal).HasPrecision(18, 2);
            entity.HasOne(detalle => detalle.Producto)
                .WithMany()
                .HasForeignKey(detalle => detalle.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categoria>().HasData(
            new { Id = -1, Nombre = "Alimentos", Descripcion = "Productos básicos" },
            new { Id = -2, Nombre = "Bebidas", Descripcion = "Bebidas sin alcohol" });
        modelBuilder.Entity<Cliente>().HasData(
            new { Id = -1, Nombre = "Consumidor final", Cedula = "000-0000000-0" });
        modelBuilder.Entity<Producto>().HasData(
            new { Id = -1, Nombre = "Arroz (libra)", Precio = 35.50m, Stock = 50, CategoriaId = -1 },
            new { Id = -2, Nombre = "Agua (500 ml)", Precio = 25m, Stock = 20, CategoriaId = -2 },
            new { Id = -3, Nombre = "Café (paquete)", Precio = 150m, Stock = 4, CategoriaId = -1 });

        modelBuilder.ApplyConfiguration(new Configurations.FacturaConfiguration());
    }
}
