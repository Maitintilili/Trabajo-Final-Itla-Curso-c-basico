using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;

namespace ProyectoFinalCsBasico.Controllers;

public sealed class FacturasController : Controller
{
    private readonly IFacturaService _facturaService;

    public FacturasController(IFacturaService facturaService) => _facturaService = facturaService;

    public async Task<IActionResult> Imprimir(int ventaId)
    {
        var factura = await _facturaService.ObtenerPorVentaIdAsync(ventaId);
        return factura is null ? NotFound() : View(factura);
    }
}
