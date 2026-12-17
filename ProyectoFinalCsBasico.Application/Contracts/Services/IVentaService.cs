using ProyectoFinalCsBasico.Application.DTOs.Ventas;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Application.Contracts.Services
{
    public interface IVentaService
    {
        Task<bool> AnularAsync(int id);
        Task<ReporteVentas> ReporteAsync(DateTime? desde, DateTime? hasta);
        Task<List<VentaListadoViewModel>> ObtenerListadoVentasAsync();
        Task<VentaDetalleViewModel?> ObtenerDetalleVentaAsync(int id);
        Task<List<Cliente>> ObtenerClientesParaSelectAsync();
        Task<List<Producto>> ObtenerProductosParaSelectAsync();
        Task<(bool Exito, string Mensaje, int? VentaId)> RegistrarVentaAsync(CrearVentaViewModel model);
    }
}
