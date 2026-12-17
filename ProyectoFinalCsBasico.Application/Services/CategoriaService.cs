using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Task<List<Categoria>> ObtenerTodasAsync()
    {
        return _categoriaRepository.ObtenerTodasAsync();
    }

    public Task<Categoria?> ObtenerPorIdAsync(int id)
    {
        return _categoriaRepository.ObtenerPorIdAsync(id);
    }

    public async Task<bool> CrearAsync(Categoria categoria)
    {
        await _categoriaRepository.AgregarAsync(categoria);
        return true;
    }

    public async Task<bool> ActualizarAsync(Categoria categoria)
    {
        var existente = await _categoriaRepository.ObtenerPorIdAsync(categoria.Id);

        if (existente is null)
            return false;

        await _categoriaRepository.ActualizarAsync(categoria);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var categoria = await _categoriaRepository.ObtenerPorIdAsync(id);

        if (categoria is null)
            return false;

        if (await _categoriaRepository.TieneProductosAsync(id))
            return false;

        await _categoriaRepository.EliminarAsync(categoria);
        return true;
    }
}