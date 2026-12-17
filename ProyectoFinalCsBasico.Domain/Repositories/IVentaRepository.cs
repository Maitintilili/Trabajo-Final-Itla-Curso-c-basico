using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories
{
    public interface IVentaRepository
    {
        Task<List<Venta>> ObtenerTodasAsync();
        Task<Venta?> ObtenerPorIdConDetallesAsync(int id);
        Task<Dictionary<int, Cliente>> ObtenerDiccionarioClientesAsync();
        Task<List<Cliente>> ObtenerClientesAsync();
        Task<List<Producto>> ObtenerProductosAsync();
        Task<Venta> RegistrarVentaConTransaccionAsync(Venta venta);
        Task<(bool Encontrada, bool YaAnulada)> AnularVentaConTransaccionAsync(int ventaId, DateTime fechaAnulacion);
        Task<List<Venta>> ObtenerVentasPorRangoAsync(DateTime desde, DateTime hastaExclusivo);
        Task<List<Producto>> ObtenerProductosBajoStockAsync(int stockMaximo);
    }
}

