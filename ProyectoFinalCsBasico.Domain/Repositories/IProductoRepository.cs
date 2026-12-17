using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> ObtenerTodasAsync(string? busqueda = null);
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<List<Categoria>> ObtenerCategoriasAsync();
    Task AgregarAsync(Producto producto);
    Task ActualizarAsync(Producto producto);
    Task EliminarAsync(Producto producto);
    Task<bool> TieneVentasAsync(int productoId);
}
