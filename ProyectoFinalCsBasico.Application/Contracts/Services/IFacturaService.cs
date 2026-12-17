using ProyectoFinalCsBasico.Application.DTOs.Facturas;

namespace ProyectoFinalCsBasico.Application.Contracts.Services;

public interface IFacturaService
{
    Task<FacturaViewModel?> ObtenerPorVentaIdAsync(int ventaId);
}
