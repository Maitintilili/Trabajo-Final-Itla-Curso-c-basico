using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.DTOs.Facturas;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _facturaRepository;

    public FacturaService(IFacturaRepository facturaRepository)
    {
        _facturaRepository = facturaRepository;
    }

    public async Task<FacturaViewModel?> ObtenerFacturaPorIdAsync(int facturaId)
    {
        var factura = await _facturaRepository.ObtenerPorIdAsync(facturaId);
        return MapearAViewModel(factura);
    }

    public async Task<FacturaViewModel?> ObtenerFacturaPorVentaIdAsync(int ventaId)
    {
        var factura = await _facturaRepository.ObtenerPorVentaIdAsync(ventaId);
        return MapearAViewModel(factura);
    }

    private static FacturaViewModel? MapearAViewModel(Factura? factura)
    {
        if (factura == null || factura.Venta == null)
            return null;

        var venta = factura.Venta;

        return new FacturaViewModel
        {
            Anulada = venta.Anulada,
            FacturaId = factura.Id,
            VentaId = venta.Id,
            Numero = $"FAC-{factura.Numero:D6}",
            Fecha = factura.Fecha,
            ClienteNombre = venta.Cliente?.Nombre ?? "Cliente General",
            ClienteDocumento = venta.Cliente?.Cedula ?? "",
            ClienteTelefono = venta.Cliente?.Telefono,
            ClienteCorreo = venta.Cliente?.Correo,
            Total = factura.Total,
            Detalles = venta.DetalleVentas.Select(d => new FacturaDetalleViewModel
            {
                ProductoNombre = d.Producto?.Nombre ?? $"Producto #{d.ProductoId}",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
