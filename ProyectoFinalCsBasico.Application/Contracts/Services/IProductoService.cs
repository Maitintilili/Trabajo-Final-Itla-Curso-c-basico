using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Application.Contracts.Services;

public interface IProductoService
{
    Task<List<Producto>> ObtenerTodasAsync(string? busqueda = null);
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<List<Categoria>> ObtenerCategoriasAsync();
    Task CrearAsync(Producto producto);
    Task<bool> ActualizarAsync(Producto producto);
    Task<bool> EliminarAsync(int id);
}
