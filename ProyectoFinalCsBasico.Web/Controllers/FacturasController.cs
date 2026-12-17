using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;

namespace ProyectoFinalCsBasico.Web.Controllers;

public class FacturasController : Controller
{
    private readonly IFacturaService _facturaService;

    public FacturasController(IFacturaService facturaService)
    {
        _facturaService = facturaService;
    }

    // Ver factura por Id de Factura: /Facturas/Detalle/5
    public async Task<IActionResult> Detalle(int id)
    {
        var modelo = await _facturaService.ObtenerFacturaPorIdAsync(id);
        if (modelo == null)
            return NotFound();

        return View(modelo);
    }

    // Ver factura desde el listado de ventas: /Facturas/PorVenta/10
    public async Task<IActionResult> PorVenta(int ventaId)
    {
        var modelo = await _facturaService.ObtenerFacturaPorVentaIdAsync(ventaId);
        if (modelo == null)
            return NotFound();

        return View("Detalle", modelo);
    }
}