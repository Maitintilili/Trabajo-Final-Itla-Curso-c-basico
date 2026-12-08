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

        public async Task<List<Venta>> ObtenerTodasAsync()
        {
            return await _context.Ventas
                .Include(v => v.Factura)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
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
            return await _context.Productos.OrderBy(p => p.Nombre).ToListAsync();
        }

        public async Task<Venta> RegistrarVentaConTransaccionAsync(Venta venta)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Validar y descontar stock
                foreach (var detalle in venta.DetalleVentas)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto == null || producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException("Stock insuficiente al procesar la venta.");

                    producto.Stock -= detalle.Cantidad;
                }

                // 2. Guardar Venta y DetalleVentas
                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();

                // 3. Generar Factura automática con número correlativo único
                int ultimoNumero = await _context.Facturas.MaxAsync(f => (int?)f.Numero) ?? 0;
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
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

