using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;

namespace PuntoVenta.Application.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _facturaRepository;

    public FacturaService(IFacturaRepository facturaRepository)
    {
        _facturaRepository = facturaRepository;
    }

    public async Task<Factura> GenerarFacturaParaVentaAsync(Venta venta)
    {
        string nuevoNumero = await GenerarSiguienteNumeroAsync();

        var factura = new Factura
        {
            Numero = nuevoNumero,
            Fecha = DateTime.Now,
            VentaId = venta.Id,
            Venta = venta,
            Total = venta.Total
        };

        await _facturaRepository.AgregarAsync(factura);
        return factura;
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

    private async Task<string> GenerarSiguienteNumeroAsync()
    {
        // Ejemplo: si el último es "FAC-000005", el siguiente será "FAC-000006"
        var ultimoNumero = await _facturaRepository.ObtenerUltimoNumeroAsync();

        int siguienteSecuencia = 1;

        if (!string.IsNullOrWhiteSpace(ultimoNumero) && ultimoNumero.StartsWith("FAC-"))
        {
            var parteNumerica = ultimoNumero.Replace("FAC-", "");
            if (int.TryParse(parteNumerica, out int numeroActual))
            {
                siguienteSecuencia = numeroActual + 1;
            }
        }

        return $"FAC-{siguienteSecuencia:D6}";
    }

    private static FacturaViewModel? MapearAViewModel(Factura? factura)
    {
        if (factura == null || factura.Venta == null)
            return null;

        var venta = factura.Venta;

        return new FacturaViewModel
        {
            FacturaId = factura.Id,
            VentaId = venta.Id,
            Numero = factura.Numero,
            Fecha = factura.Fecha,
            ClienteNombre = venta.Cliente?.Nombre ?? "Cliente General",
            ClienteDocumento = venta.Cliente?.CedulaRnc ?? "",
            ClienteTelefono = venta.Cliente?.Telefono,
            ClienteCorreo = venta.Cliente?.Correo,
            Total = factura.Total,
            Detalles = venta.Detalles.Select(d => new FacturaDetalleViewModel
            {
                ProductoNombre = d.Producto?.Nombre ?? $"Producto #{d.ProductoId}",
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}