using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

namespace ProyectoFinalCsBasico.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context) => _context = context;

    public Task<List<Producto>> ObtenerTodasAsync(string? busqueda = null)
    {
        var consulta = _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Categoria)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
            consulta = consulta.Where(producto => producto.Nombre.Contains(busqueda));

        return consulta.OrderBy(producto => producto.Nombre).ToListAsync();
    }

    public Task<Producto?> ObtenerPorIdAsync(int id) => _context.Productos.AsNoTracking()
        .Include(producto => producto.Categoria)
        .FirstOrDefaultAsync(producto => producto.Id == id);

    public Task<List<Categoria>> ObtenerCategoriasAsync() => _context.Categorias
        .AsNoTracking()
        .OrderBy(categoria => categoria.Nombre)
        .ToListAsync();

    public async Task AgregarAsync(Producto producto)
    {
        await _context.Productos.AddAsync(producto);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Producto producto)
    {
        _context.Productos.Update(producto);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Producto producto)
    {
        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
    }

    public Task<bool> TieneVentasAsync(int productoId) => _context.DetallesVenta
        .AnyAsync(detalle => detalle.ProductoId == productoId);
}
