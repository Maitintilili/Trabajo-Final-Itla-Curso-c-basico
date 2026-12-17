using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.Services;

namespace ProyectoFinalCsBasico.Controllers;

public sealed class ReportesController : Controller
{
    private readonly IVentaService _ventaService;
    private readonly BusinessClock _clock;

    public ReportesController(IVentaService ventaService, BusinessClock clock)
    {
        _ventaService = ventaService;
        _clock = clock;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, int stockMaximo = 5)
    {
        var hoy = _clock.Today;
        var fechaDesde = desde?.Date ?? new DateTime(hoy.Year, hoy.Month, 1);
        var fechaHasta = hasta?.Date ?? hoy;
        var reporte = await _ventaService.ObtenerReporteAsync(fechaDesde, fechaHasta, stockMaximo);
        return View(reporte);
    }
}
