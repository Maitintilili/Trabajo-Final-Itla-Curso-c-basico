using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository) => _repository = repository;

    public Task<List<Producto>> ObtenerTodasAsync(string? busqueda = null)
        => _repository.ObtenerTodasAsync(busqueda);

    public Task<Producto?> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);

    public Task<List<Categoria>> ObtenerCategoriasAsync() => _repository.ObtenerCategoriasAsync();

    public Task CrearAsync(Producto producto) => _repository.AgregarAsync(producto);

    public async Task<bool> ActualizarAsync(Producto producto)
    {
        var existente = await _repository.ObtenerPorIdAsync(producto.Id);
        if (existente is null) return false;

        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Stock = producto.Stock;
        existente.CategoriaId = producto.CategoriaId;

        await _repository.ActualizarAsync(existente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var producto = await _repository.ObtenerPorIdAsync(id);
        if (producto is null || await _repository.TieneVentasAsync(id)) return false;
        await _repository.EliminarAsync(producto);
        return true;
    }
}
