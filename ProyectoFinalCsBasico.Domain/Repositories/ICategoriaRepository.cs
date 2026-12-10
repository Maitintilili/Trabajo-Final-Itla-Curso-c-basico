using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ObtenerTodasAsync();
    Task<Categoria?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Categoria categoria);
    Task ActualizarAsync(Categoria categoria);
    Task EliminarAsync(Categoria categoria);
    Task<bool> TieneProductosAsync(int categoriaId);
}