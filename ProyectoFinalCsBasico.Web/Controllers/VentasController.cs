using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Application.DTOs.Ventas;

namespace ProyectoFinalCsBasico.Web.Controllers
{
    public class VentasController : Controller
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _ventaService.ObtenerListadoVentasAsync();
            return View(ventas);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            TempData["Mensaje"] = await _ventaService.AnularAsync(id)
                ? "Venta anulada. Se devolvieron las unidades al inventario."
                : "La venta no existe o ya estaba anulada.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Reportes(DateTime? desde, DateTime? hasta)
        {
            if (desde > hasta) ModelState.AddModelError("", "La fecha inicial debe ser anterior o igual a la final.");
            return View(await _ventaService.ReporteAsync(desde, hasta));
        }

        public async Task<IActionResult> Details(int id)
        {
            var venta = await _ventaService.ObtenerDetalleVentaAsync(id);
            if (venta == null) return NotFound();
            return View(venta);
        }

        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();
            return View(new CrearVentaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearVentaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarListasAsync();
                return View(model);
            }
            var resultado = await _ventaService.RegistrarVentaAsync(model);
            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
                return RedirectToAction(nameof(Details), new { id = resultado.VentaId });
            }

            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarListasAsync();
            return View(model);
        }

        private async Task CargarListasAsync()
        {
            ViewBag.Clientes = await _ventaService.ObtenerClientesParaSelectAsync();
            ViewBag.Productos = await _ventaService.ObtenerProductosParaSelectAsync();
        }
    }
}
