using Microsoft.EntityFrameworkCore;
using ProyectoFinalCsBasico.Domain.Entities;
using ProyectoFinalCsBasico.Domain.Repositories;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

namespace ProyectoFinalCsBasico.Infrastructure.Repositories;

public sealed class FacturaRepository : IFacturaRepository
{
    private readonly AppDbContext _context;

    public FacturaRepository(AppDbContext context) => _context = context;

    public Task<Factura?> ObtenerPorVentaIdAsync(int ventaId) => _context.Facturas
        .AsNoTracking()
        .Include(f => f.Venta)
            .ThenInclude(v => v.DetalleVentas)
                .ThenInclude(d => d.Producto)
        .FirstOrDefaultAsync(f => f.VentaId == ventaId);

    public Task<Cliente?> ObtenerClienteAsync(int clienteId) => _context.Clientes
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == clienteId);
}
