using Microsoft.Extensions.Configuration;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.DTOs.Facturas;
using ProyectoFinalCsBasico.Domain.Repositories;

namespace ProyectoFinalCsBasico.Application.Services;

public sealed class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _facturaRepository;
    private readonly IConfiguration _configuration;

    public FacturaService(IFacturaRepository facturaRepository, IConfiguration configuration)
    {
        _facturaRepository = facturaRepository;
        _configuration = configuration;
    }

    public async Task<FacturaViewModel?> ObtenerPorVentaIdAsync(int ventaId)
    {
        var factura = await _facturaRepository.ObtenerPorVentaIdAsync(ventaId);
        if (factura?.Venta is not { } venta)
            return null;

        var cliente = await _facturaRepository.ObtenerClienteAsync(venta.ClienteId);

        return new FacturaViewModel
        {
            FacturaId = factura.id,
            VentaId = venta.Id,
            Numero = $"FAC-{factura.Numero:D6}",
            Fecha = factura.Fecha,
            NombreNegocio = _configuration["Business:Name"] ?? "Mi negocio",
            RncNegocio = _configuration["Business:Rnc"] ?? string.Empty,
            DireccionNegocio = _configuration["Business:Address"] ?? string.Empty,
            TelefonoNegocio = _configuration["Business:Phone"] ?? string.Empty,
            ClienteNombre = cliente?.Nombre ?? $"Cliente #{venta.ClienteId}",
            ClienteDocumento = cliente?.Cedula ?? string.Empty,
            ClienteTelefono = cliente?.Telefono,
            ClienteCorreo = cliente?.Correo,
            Total = factura.Total,
            Anulada = factura.Anulada,
            Detalles = venta.DetalleVentas.Select(detalle => new FacturaDetalleViewModel
            {
                ProductoNombre = detalle.Producto?.Nombre ?? $"Producto #{detalle.ProductoId}",
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.Subtotal
            }).ToList()
        };
    }
}
