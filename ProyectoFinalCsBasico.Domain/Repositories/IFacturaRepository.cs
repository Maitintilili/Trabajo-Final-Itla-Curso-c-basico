using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories;

public interface IFacturaRepository
{
    Task<Factura?> ObtenerPorVentaIdAsync(int ventaId);
    Task<Cliente?> ObtenerClienteAsync(int clienteId);
}
