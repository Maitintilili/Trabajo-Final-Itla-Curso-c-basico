using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface IFacturaRepository
{
    Task<Factura?> ObtenerPorIdAsync(int id);
    Task<Factura?> ObtenerPorVentaIdAsync(int ventaId);
    Task<string?> ObtenerUltimoNumeroAsync();
    Task AgregarAsync(Factura factura);
}