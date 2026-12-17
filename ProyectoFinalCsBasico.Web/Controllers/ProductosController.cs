using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Controllers;

public class ProductosController : Controller
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService) => _productoService = productoService;

    public async Task<IActionResult> Index(string? busqueda)
    {
        ViewData["Busqueda"] = busqueda;
        return View(await _productoService.ObtenerTodasAsync(busqueda));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var producto = await _productoService.ObtenerPorIdAsync(id.Value);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Precio,Stock,CategoriaId")] Producto producto)
    {
        ModelState.Remove(nameof(Producto.Categoria));
        if (ModelState.IsValid)
        {
            var categorias = await _productoService.ObtenerCategoriasAsync();
            if (!categorias.Any(categoria => categoria.Id == producto.CategoriaId))
                ModelState.AddModelError(nameof(Producto.CategoriaId), "Selecciona una categoría válida.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(producto.CategoriaId);
            return View(producto);
        }
        await _productoService.CrearAsync(producto);
        TempData["Mensaje"] = "El producto se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var producto = await _productoService.ObtenerPorIdAsync(id.Value);
        if (producto is null) return NotFound();
        await CargarCategoriasAsync(producto.CategoriaId);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Precio,Stock,CategoriaId")] Producto producto)
    {
        if (id != producto.Id) return BadRequest();
        ModelState.Remove(nameof(Producto.Categoria));
        if (ModelState.IsValid)
        {
            var categorias = await _productoService.ObtenerCategoriasAsync();
            if (!categorias.Any(categoria => categoria.Id == producto.CategoriaId))
                ModelState.AddModelError(nameof(Producto.CategoriaId), "Selecciona una categoría válida.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync(producto.CategoriaId);
            return View(producto);
        }
        if (!await _productoService.ActualizarAsync(producto)) return NotFound();
        TempData["Mensaje"] = "El producto se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var producto = await _productoService.ObtenerPorIdAsync(id.Value);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _productoService.ObtenerPorIdAsync(id) is null) return NotFound();
        if (!await _productoService.EliminarAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este producto porque aparece en una o más ventas.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Mensaje"] = "El producto se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategoriasAsync(int? categoriaSeleccionada = null)
    {
        var categorias = await _productoService.ObtenerCategoriasAsync();
        ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", categoriaSeleccionada);
        ViewBag.HayCategorias = categorias.Count > 0;
    }
}