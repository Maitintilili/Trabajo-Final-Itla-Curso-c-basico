using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

namespace ProyectoFinalCsBasico.Infrastructure.Repositories;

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
                .ThenInclude(v => v.DetalleVentas)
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
                .ThenInclude(v => v.DetalleVentas)
                    .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.VentaId == ventaId);
    }

}