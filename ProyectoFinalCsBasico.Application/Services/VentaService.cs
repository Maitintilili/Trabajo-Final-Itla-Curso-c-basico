using Microsoft.Extensions.Logging;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.DTOs.Ventas;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Exceptions;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly ILogger<VentaService> _logger;
        private readonly BusinessClock _clock;

        public VentaService(IVentaRepository ventaRepository, ILogger<VentaService> logger, BusinessClock clock)
        {
            _ventaRepository = ventaRepository;
            _logger = logger;
            _clock = clock;
        }

        public async Task<List<VentaListadoViewModel>> ObtenerListadoVentasAsync()
        {
            var ventas = await _ventaRepository.ObtenerTodasAsync();
            var clientes = await _ventaRepository.ObtenerDiccionarioClientesAsync();

            return ventas.Select(v =>
            {
                clientes.TryGetValue(v.ClienteId, out var cliente);
                return new VentaListadoViewModel
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    ClienteNombre = cliente?.Nombre ?? $"Cliente #{v.ClienteId}",
                    Total = v.Total,
                    NumeroFactura = v.Factura != null ? $"FAC-{v.Factura.Numero:D6}" : "Sin factura",
                    Anulada = v.Anulada
                };
            }).ToList();
        }

        public async Task<VentaDetalleViewModel?> ObtenerDetalleVentaAsync(int id)
        {
            var venta = await _ventaRepository.ObtenerPorIdConDetallesAsync(id);
            if (venta == null) return null;

            var clientes = await _ventaRepository.ObtenerDiccionarioClientesAsync();
            clientes.TryGetValue(venta.ClienteId, out var cliente);

            return new VentaDetalleViewModel
            {
                Id = venta.Id,
                Fecha = venta.Fecha,
                ClienteNombre = cliente?.Nombre ?? $"Cliente #{venta.ClienteId}",
                ClienteCedula = cliente?.Cedula ?? "N/D",
                Total = venta.Total,
                NumeroFactura = venta.Factura != null ? $"FAC-{venta.Factura.Numero:D6}" : "Sin factura",
                Anulada = venta.Anulada,
                FechaAnulacion = venta.FechaAnulacion,
                Detalles = venta.DetalleVentas.Select(d => new DetalleVentaItemViewModel
                {
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.Producto?.Nombre ?? $"Producto #{d.ProductoId}",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList()
            };
        }

        public async Task<List<Cliente>> ObtenerClientesParaSelectAsync()
        {
            return await _ventaRepository.ObtenerClientesAsync();
        }

        public async Task<List<Producto>> ObtenerProductosParaSelectAsync()
        {
            return await _ventaRepository.ObtenerProductosAsync();
        }

        public async Task<(bool Exito, string Mensaje, int? VentaId)> RegistrarVentaAsync(CrearVentaViewModel model)
        {
            if (model.ClienteId <= 0)
                return (false, "Debe seleccionar un cliente válido.", null);

            if (model.Detalles == null || !model.Detalles.Any())
                return (false, "La venta debe tener al menos un producto.", null);

            if (model.Detalles.Any(detalle => detalle is null || detalle.ProductoId <= 0 || detalle.Cantidad <= 0))
                return (false, "Cada línea debe tener un producto válido y una cantidad mayor que cero.", null);

            List<(int ProductoId, int Cantidad)> itemsAgrupados;
            try
            {
                itemsAgrupados = model.Detalles
                    .GroupBy(d => d.ProductoId)
                    .Select(g => (ProductoId: g.Key, Cantidad: g.Sum(x => x.Cantidad)))
                    .ToList();
            }
            catch (OverflowException)
            {
                return (false, "La cantidad total solicitada es demasiado grande.", null);
            }

            var productosDb = await _ventaRepository.ObtenerProductosAsync();
            var detallesEntidad = new List<DetalleVenta>();
            decimal totalVenta = 0;

            foreach (var item in itemsAgrupados)
            {
                var producto = productosDb.FirstOrDefault(p => p.Id == item.ProductoId);
                if (producto == null)
                    return (false, $"El producto seleccionado (ID {item.ProductoId}) no existe.", null);

                if (item.Cantidad > producto.Stock)
                    return (false, $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.", null);

                decimal subtotal;
                try
                {
                    subtotal = checked(producto.Precio * item.Cantidad);
                    totalVenta = checked(totalVenta + subtotal);
                }
                catch (OverflowException)
                {
                    return (false, "El total de la venta excede el máximo permitido.", null);
                }

                detallesEntidad.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                });
            }

            var nuevaVenta = new Venta
            {
                Fecha = _clock.Now,
                ClienteId = model.ClienteId,
                Total = totalVenta,
                DetalleVentas = detallesEntidad
            };

            try
            {
                var ventaGuardada = await _ventaRepository.RegistrarVentaConTransaccionAsync(nuevaVenta);
                return (true, "Venta registrada y factura generada correctamente.", ventaGuardada.Id);
            }
            catch (OperacionVentaException ex)
            {
                _logger.LogWarning(ex, "No se pudo registrar la venta para el cliente {ClienteId}.", model.ClienteId);
                return (false, ex.Message, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al registrar una venta para el cliente {ClienteId}.", model.ClienteId);
                return (false, "No se pudo registrar la venta. Verifica los datos e inténtalo de nuevo.", null);
            }
        }

        public async Task<(bool Exito, string Mensaje)> AnularVentaAsync(int ventaId)
        {
            try
            {
                var resultado = await _ventaRepository.AnularVentaConTransaccionAsync(ventaId, _clock.Now);
                if (!resultado.Encontrada)
                    return (false, "No se encontró la venta indicada.");
                if (resultado.YaAnulada)
                    return (false, "Esta venta ya estaba anulada; no se modificó el stock.");
                return (true, "Venta anulada y existencias devueltas correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al anular la venta {VentaId}.", ventaId);
                return (false, "No se pudo anular la venta. No se realizaron cambios.");
            }
        }

        public async Task<ReporteViewModel> ObtenerReporteAsync(DateTime desde, DateTime hasta, int stockMaximo)
        {
            var reporte = new ReporteViewModel
            {
                Desde = desde.Date,
                Hasta = hasta.Date,
                StockMaximo = Math.Max(0, stockMaximo)
            };

            if (desde.Date > hasta.Date)
            {
                reporte.MensajeError = "La fecha inicial no puede ser posterior a la fecha final.";
                return reporte;
            }

            var ventas = await _ventaRepository.ObtenerVentasPorRangoAsync(desde.Date, hasta.Date.AddDays(1));
            var clientes = await _ventaRepository.ObtenerDiccionarioClientesAsync();
            reporte.Ventas = ventas.Select(v =>
            {
                clientes.TryGetValue(v.ClienteId, out var cliente);
                return new VentaReporteItemViewModel
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    Cliente = cliente?.Nombre ?? $"Cliente #{v.ClienteId}",
                    Factura = v.Factura is null ? "Sin factura" : $"FAC-{v.Factura.Numero:D6}",
                    Total = v.Total
                };
            }).ToList();
            reporte.CantidadVentas = reporte.Ventas.Count;
            reporte.TotalVentas = reporte.Ventas.Sum(v => v.Total);
            reporte.ProductosBajoStock = (await _ventaRepository.ObtenerProductosBajoStockAsync(reporte.StockMaximo))
                .Select(p => new ProductoStockBajoViewModel
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Stock = p.Stock,
                    Categoria = p.Categoria?.Nombre ?? "Sin categoría"
                }).ToList();
            reporte.ProductosMasVendidos = ventas
                .SelectMany(v => v.DetalleVentas)
                .GroupBy(d => new { d.ProductoId, Nombre = d.Producto?.Nombre ?? $"Producto #{d.ProductoId}" })
                .Select(g => new ProductoMasVendidoViewModel
                {
                    Id = g.Key.ProductoId,
                    Nombre = g.Key.Nombre,
                    UnidadesVendidas = g.Sum(d => d.Cantidad),
                    Ingresos = g.Sum(d => d.Subtotal)
                })
                .OrderByDescending(p => p.UnidadesVendidas)
                .ThenBy(p => p.Nombre)
                .Take(10)
                .ToList();
            return reporte;
        }
    }
}

