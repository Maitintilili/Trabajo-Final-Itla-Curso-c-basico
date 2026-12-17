using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.DTOs.Ventas;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;

        public VentaService(IVentaRepository ventaRepository)
        {
            _ventaRepository = ventaRepository;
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
                    NumeroFactura = v.Factura != null ? $"FAC-{v.Factura.Numero:D6}" : "Sin factura"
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

            var itemsAgrupados = model.Detalles
                .GroupBy(d => d.ProductoId)
                .Select(g => new { ProductoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
                .ToList();

            var productosDb = await _ventaRepository.ObtenerProductosAsync();
            var detallesEntidad = new List<DetalleVenta>();
            decimal totalVenta = 0;

            foreach (var item in itemsAgrupados)
            {
                if (item.Cantidad <= 0)
                    return (false, "La cantidad de cada producto debe ser mayor que 0.", null);

                var producto = productosDb.FirstOrDefault(p => p.Id == item.ProductoId);
                if (producto == null)
                    return (false, $"El producto seleccionado (ID {item.ProductoId}) no existe.", null);

                if (item.Cantidad > producto.Stock)
                    return (false, $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.", null);

                decimal subtotal = producto.Precio * item.Cantidad;
                totalVenta += subtotal;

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
                Fecha = DateTime.Now,
                ClienteId = model.ClienteId,
                Total = totalVenta,
                DetalleVentas = detallesEntidad
            };

            try
            {
                var ventaGuardada = await _ventaRepository.RegistrarVentaConTransaccionAsync(nuevaVenta);
                return (true, "Venta registrada y factura generada correctamente.", ventaGuardada.Id);
            }
            catch (Exception ex)
            {
                return (false, $"Error al registrar la venta: {ex.Message}", null);
            }
        }
    }
}

