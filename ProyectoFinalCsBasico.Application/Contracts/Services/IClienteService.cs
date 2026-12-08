using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Application.Contracts.Services;

public interface IClienteService
{
    Task<List<Cliente>> ObtenerTodasAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task CrearAsync(Cliente cliente);
    Task<bool> ActualizarAsync(Cliente cliente);
    Task<bool> EliminarAsync(int id);
}
