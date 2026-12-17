using Microsoft.AspNetCore.Mvc;
using ProyectoFinalCsBasico.Application.Contracts.Services;
using ProyectoFinalCsBasico.Domain.Entities;

namespace ProyectoFinalCsBasico.Controllers;

public class ClientesController : Controller
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService) => _clienteService = clienteService;

    public async Task<IActionResult> Index()
        => View(await _clienteService.ObtenerTodasAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _clienteService.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Cedula,Telefono,Correo")] Cliente cliente)
    {
        if (!ModelState.IsValid) return View(cliente);
        await _clienteService.CrearAsync(cliente);
        TempData["Mensaje"] = "El cliente se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _clienteService.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Cedula,Telefono,Correo")] Cliente cliente)
    {
        if (id != cliente.Id) return BadRequest();
        if (!ModelState.IsValid) return View(cliente);
        if (!await _clienteService.ActualizarAsync(cliente)) return NotFound();
        TempData["Mensaje"] = "El cliente se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var cliente = await _clienteService.ObtenerPorIdAsync(id.Value);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _clienteService.ObtenerPorIdAsync(id) is null) return NotFound();
        if (!await _clienteService.EliminarAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este cliente porque aparece en una o más ventas.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Mensaje"] = "El cliente se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
