using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories;

public interface IFacturaRepository
{
    Task<Factura?> ObtenerPorIdAsync(int id);
    Task<Factura?> ObtenerPorVentaIdAsync(int ventaId);
}