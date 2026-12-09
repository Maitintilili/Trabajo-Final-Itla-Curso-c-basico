using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Interfaces;

public interface IFacturaService
{
    // Genera el objeto Factura con número correlativo al confirmar una venta
    Task<Factura> GenerarFacturaParaVentaAsync(Venta venta);

    // Obtiene los datos listos para mostrar/imprimir una factura
    Task<FacturaViewModel?> ObtenerFacturaPorIdAsync(int facturaId);
    Task<FacturaViewModel?> ObtenerFacturaPorVentaIdAsync(int ventaId);
}