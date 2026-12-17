using Microsoft.EntityFrameworkCore;
using System.Data;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Exceptions;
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
            return await _context.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<List<Producto>> ObtenerProductosAsync()
        {
            return await _context.Productos.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync();
        }

        public async Task<Venta> RegistrarVentaConTransaccionAsync(Venta venta)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cliente = await _context.Clientes
                    .FromSqlInterpolated($"SELECT * FROM [Clientes] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {venta.ClienteId}")
                    .SingleOrDefaultAsync();
                if (cliente is null)
                    throw new OperacionVentaException("El cliente seleccionado ya no existe. Actualiza la página e inténtalo de nuevo.");

                // Bloquea cada producto en orden estable para validar y descontar el stock sin ventas simultáneas duplicadas.
                decimal totalVenta = 0;
                foreach (var detalle in venta.DetalleVentas.OrderBy(d => d.ProductoId))
                {
                    if (detalle.Cantidad <= 0)
                        throw new OperacionVentaException("La cantidad de cada producto debe ser mayor que cero.");

                    var producto = await _context.Productos
                        .FromSqlInterpolated($"SELECT * FROM [Productos] WITH (UPDLOCK, ROWLOCK) WHERE [Id] = {detalle.ProductoId}")
                        .SingleOrDefaultAsync();
                    if (producto is null)
                        throw new OperacionVentaException("Uno de los productos ya no existe. Actualiza la página e inténtalo de nuevo.");
                    if (producto.Stock < detalle.Cantidad)
                        throw new OperacionVentaException($"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {detalle.Cantidad}.");

                    producto.Stock -= detalle.Cantidad;
                    detalle.PrecioUnitario = producto.Precio;
                    try
                    {
                        detalle.Subtotal = checked(producto.Precio * detalle.Cantidad);
                        totalVenta = checked(totalVenta + detalle.Subtotal);
                    }
                    catch (OverflowException)
                    {
                        throw new OperacionVentaException("El total de la venta excede el máximo permitido.");
                    }
                }
                venta.Total = totalVenta;

                // 2. Guardar Venta y DetalleVentas
                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();

                // Serializa la asignación del consecutivo incluso si hay varias instancias de la aplicación.
                await _context.Database.ExecuteSqlRawAsync("""
                    DECLARE @resultado int;
                    EXEC @resultado = sys.sp_getapplock
                        @Resource = N'PuntoVenta:NumeroFactura',
                        @LockMode = N'Exclusive',
                        @LockOwner = N'Transaction',
                        @LockTimeout = 15000;
                    IF @resultado < 0
                        THROW 51000, 'No se pudo reservar el número de factura. Inténtalo de nuevo.', 1;
                    """);

                // 3. Generar factura con número correlativo protegido por bloqueo y restricción única.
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

        public async Task<(bool Encontrada, bool YaAnulada)> AnularVentaConTransaccionAsync(int ventaId, DateTime fechaAnulacion)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var venta = await _context.Ventas
                    .Include(v => v.DetalleVentas)
                    .Include(v => v.Factura)
                    .SingleOrDefaultAsync(v => v.Id == ventaId);
                if (venta is null)
                {
                    await transaction.RollbackAsync();
                    return (false, false);
                }
                if (venta.Anulada)
                {
                    await transaction.RollbackAsync();
                    return (true, true);
                }

                foreach (var detalle in venta.DetalleVentas)
                {
                    var producto = await _context.Productos.SingleOrDefaultAsync(p => p.Id == detalle.ProductoId);
                    if (producto is null)
                        throw new InvalidOperationException($"No se encontró el producto {detalle.ProductoId} para devolver las existencias.");
                    producto.Stock = checked(producto.Stock + detalle.Cantidad);
                }

                venta.Anulada = true;
                venta.FechaAnulacion = fechaAnulacion;
                if (venta.Factura is not null)
                    venta.Factura.Anulada = true;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, false);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Venta>> ObtenerVentasPorRangoAsync(DateTime desde, DateTime hastaExclusivo)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Where(v => !v.Anulada && v.Fecha >= desde && v.Fecha < hastaExclusivo)
                .Include(v => v.Factura)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(d => d.Producto)
                .OrderBy(v => v.Fecha)
                .ToListAsync();
        }

        public async Task<List<Producto>> ObtenerProductosBajoStockAsync(int stockMaximo)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= stockMaximo)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }
    }
}

