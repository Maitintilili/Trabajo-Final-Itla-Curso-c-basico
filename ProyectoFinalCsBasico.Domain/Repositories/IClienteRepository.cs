using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> ObtenerTodasAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Cliente cliente);
    Task ActualizarAsync(Cliente cliente);
    Task EliminarAsync(Cliente cliente);
    Task<bool> TieneVentasAsync(int clienteId);
}
