using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;

namespace ProyectoFinalCsBasico.Web.Controllers;

public class InicioController(IVentaService ventas) : Controller
{
    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.Today;
        return View(await ventas.ReporteAsync(hoy, hoy));
    }
}
