using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly AppDbContext _context;

    public FacturaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Factura?> ObtenerPorIdAsync(int id)
    {
        return await _context.Facturas
            .AsNoTracking()
            .Include(f => f.Venta!)
                .ThenInclude(v => v.Cliente)
            .Include(f => f.Venta!)
                .ThenInclude(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<Factura?> ObtenerPorVentaIdAsync(int ventaId)
    {
        return await _context.Facturas
            .AsNoTracking()
            .Include(f => f.Venta!)
                .ThenInclude(v => v.Cliente)
            .Include(f => f.Venta!)
                .ThenInclude(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.VentaId == ventaId);
    }

    public async Task<string?> ObtenerUltimoNumeroAsync()
    {
        return await _context.Facturas
            .OrderByDescending(f => f.Id)
            .Select(f => f.Numero)
            .FirstOrDefaultAsync();
    }

    public async Task AgregarAsync(Factura factura)
    {
        await _context.Facturas.AddAsync(factura);
    }
}