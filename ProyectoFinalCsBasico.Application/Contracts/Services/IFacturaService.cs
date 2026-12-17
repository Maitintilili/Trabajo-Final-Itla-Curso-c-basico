using ProyectoFinalCsBasico.Application.DTOs.Facturas;

namespace ProyectoFinalCsBasico.Application.Contracts.Services;

public interface IFacturaService
{
    // Obtiene los datos listos para mostrar/imprimir una factura
    Task<FacturaViewModel?> ObtenerFacturaPorIdAsync(int facturaId);
    Task<FacturaViewModel?> ObtenerFacturaPorVentaIdAsync(int ventaId);
}