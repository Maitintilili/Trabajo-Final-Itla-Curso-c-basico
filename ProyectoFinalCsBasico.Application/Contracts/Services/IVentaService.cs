using ProyectoFinalCsBasico.Application.DTOs.Ventas;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Application.Contracts.Services
{
    public interface IVentaService
    {
        Task<List<VentaListadoViewModel>> ObtenerListadoVentasAsync();
        Task<VentaDetalleViewModel?> ObtenerDetalleVentaAsync(int id);
        Task<List<Cliente>> ObtenerClientesParaSelectAsync();
        Task<List<Producto>> ObtenerProductosParaSelectAsync();
        Task<(bool Exito, string Mensaje, int? VentaId)> RegistrarVentaAsync(CrearVentaViewModel model);
        Task<(bool Exito, string Mensaje)> AnularVentaAsync(int ventaId);
        Task<ReporteViewModel> ObtenerReporteAsync(DateTime desde, DateTime hasta, int stockMaximo);
    }
}

