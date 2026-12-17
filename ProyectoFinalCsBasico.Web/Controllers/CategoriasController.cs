using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Controllers;

public class CategoriasController : Controller
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _categoriaService.ObtenerTodasAsync();
        return View(categorias);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var categoria = await _categoriaService.ObtenerPorIdAsync(id.Value);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] Categoria categoria)
    {
        if (!ModelState.IsValid) return View(categoria);
        await _categoriaService.CrearAsync(categoria);
        TempData["Mensaje"] = "La categoría se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var categoria = await _categoriaService.ObtenerPorIdAsync(id.Value);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion")] Categoria categoria)
    {
        if (id != categoria.Id) return BadRequest();
        if (!ModelState.IsValid) return View(categoria);
        if (!await _categoriaService.ActualizarAsync(categoria)) return NotFound();
        TempData["Mensaje"] = "La categoría se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var categoria = await _categoriaService.ObtenerPorIdAsync(id.Value);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _categoriaService.ObtenerPorIdAsync(id) is null) return NotFound();
        if (!await _categoriaService.EliminarAsync(id))
        {
            TempData["Error"] = "No se puede eliminar esta categoría porque tiene productos asociados.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Mensaje"] = "La categoría se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
