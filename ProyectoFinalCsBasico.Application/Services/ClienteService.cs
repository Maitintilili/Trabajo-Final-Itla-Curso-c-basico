using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository) => _repository = repository;

    public Task<List<Cliente>> ObtenerTodasAsync() => _repository.ObtenerTodasAsync();

    public Task<Cliente?> ObtenerPorIdAsync(int id) => _repository.ObtenerPorIdAsync(id);

    public Task CrearAsync(Cliente cliente) => _repository.AgregarAsync(cliente);

    public async Task<bool> ActualizarAsync(Cliente cliente)
    {
        if (await _repository.ObtenerPorIdAsync(cliente.Id) is null) return false;
        await _repository.ActualizarAsync(cliente);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente is null || await _repository.TieneVentasAsync(id)) return false;
        await _repository.EliminarAsync(cliente);
        return true;
    }
}
