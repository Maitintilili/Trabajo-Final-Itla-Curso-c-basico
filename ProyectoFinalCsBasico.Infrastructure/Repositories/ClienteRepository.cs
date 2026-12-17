using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

namespace ProyectoFinalCsBasico.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context) => _context = context;

    public Task<List<Cliente>> ObtenerTodasAsync() => _context.Clientes
        .AsNoTracking()
        .OrderBy(cliente => cliente.Nombre)
        .ToListAsync();

    public Task<Cliente?> ObtenerPorIdAsync(int id) => _context.Clientes.AsNoTracking()
        .FirstOrDefaultAsync(cliente => cliente.Id == id);

    public async Task AgregarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }

    public Task<bool> TieneVentasAsync(int clienteId) => _context.Ventas
        .AnyAsync(venta => venta.ClienteId == clienteId);
}
