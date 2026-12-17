using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

namespace ProyectoFinalCsBasico.Infrastructure.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly AppDbContext _context;

        public VentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Venta>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null, bool incluirDetalles = false)
        {
            var query = _context.Ventas.AsNoTracking().Include(v => v.Cliente)
                .Include(v => v.Factura).AsQueryable();
            if (incluirDetalles) query = query.Include(v => v.DetalleVentas).ThenInclude(d => d.Producto);
            if (desde.HasValue) query = query.Where(v => v.Fecha >= desde.Value.Date);
            if (hasta.HasValue) query = query.Where(v => v.Fecha.Date <= hasta.Value.Date);
            return await query.OrderByDescending(v => v.Fecha).ToListAsync();
        }

        public async Task<bool> AnularAsync(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            var actualizadas = await _context.Ventas.Where(v => v.Id == id && !v.Anulada)
                .ExecuteUpdateAsync(set => set.SetProperty(v => v.Anulada, true));
            if (actualizadas == 0) return false;

            var detalles = await _context.DetallesVenta.Where(d => d.VentasId == id)
                .OrderBy(d => d.ProductoId).ToListAsync();
            foreach (var detalle in detalles)
            {
                await _context.Productos.Where(p => p.Id == detalle.ProductoId)
                    .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock + detalle.Cantidad));
            }
            await transaction.CommitAsync();
            return true;
        }

        public async Task<Venta?> ObtenerPorIdConDetallesAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Factura)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Dictionary<int, Cliente>> ObtenerDiccionarioClientesAsync()
        {
            return await _context.Clientes.ToDictionaryAsync(c => c.Id);
        }

        public async Task<List<Cliente>> ObtenerClientesAsync()
        {
            return await _context.Clientes.OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<List<Producto>> ObtenerProductosAsync()
        {
            return await _context.Productos.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync();
        }

        public async Task<Venta> RegistrarVentaConTransaccionAsync(Venta venta)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Validar y descontar stock
                foreach (var detalle in venta.DetalleVentas.OrderBy(d => d.ProductoId))
                {
                    var filas = await _context.Productos
                        .Where(p => p.Id == detalle.ProductoId && p.Stock >= detalle.Cantidad
                            && p.Precio == detalle.PrecioUnitario)
                        .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock - detalle.Cantidad));
                    if (filas == 0)
                        throw new InvalidOperationException("Cambió el precio o el stock. Revise la venta.");
                }

                // 2. Guardar Venta y DetalleVentas
                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();

                // 3. Generar Factura automática con número correlativo único
                int ultimoNumero = await _context.Database.SqlQuery<int>(
                    $"SELECT COALESCE(MAX(Numero), 0) AS [Value] FROM Facturas WITH (UPDLOCK, HOLDLOCK)").SingleAsync();
                var factura = new Factura
                {
                    Numero = ultimoNumero + 1,
                    Fecha = venta.Fecha,
                    VentaId = venta.Id,
                    Total = venta.Total
                };

                _context.Facturas.Add(factura);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return venta;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("No se pudo guardar la venta. No se descontó inventario. Revise los datos e intente de nuevo.", ex);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
