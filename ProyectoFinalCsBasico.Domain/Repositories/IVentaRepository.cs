using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Domain.Repositories
{
    public interface IVentaRepository
    {
        Task<List<Venta>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null, bool incluirDetalles = false);
        Task<bool> AnularAsync(int id);
        Task<Venta?> ObtenerPorIdConDetallesAsync(int id);
        Task<Dictionary<int, Cliente>> ObtenerDiccionarioClientesAsync();
        Task<List<Cliente>> ObtenerClientesAsync();
        Task<List<Producto>> ObtenerProductosAsync();
        Task<Venta> RegistrarVentaConTransaccionAsync(Venta venta);
    }
}
