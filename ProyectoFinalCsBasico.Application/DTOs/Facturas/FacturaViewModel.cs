namespace ProyectoFinalCsBasico.Application.DTOs.Facturas;

public sealed class FacturaViewModel
{
    public int FacturaId { get; init; }
    public int VentaId { get; init; }
    public string Numero { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string NombreNegocio { get; init; } = "Mi negocio";
    public string RncNegocio { get; init; } = string.Empty;
    public string DireccionNegocio { get; init; } = string.Empty;
    public string TelefonoNegocio { get; init; } = string.Empty;
    public string ClienteNombre { get; init; } = string.Empty;
    public string ClienteDocumento { get; init; } = string.Empty;
    public string? ClienteTelefono { get; init; }
    public string? ClienteCorreo { get; init; }
    public decimal Total { get; init; }
    public bool Anulada { get; init; }
    public List<FacturaDetalleViewModel> Detalles { get; init; } = [];
}

public sealed class FacturaDetalleViewModel
{
    public string ProductoNombre { get; init; } = string.Empty;
    public int Cantidad { get; init; }
    public decimal PrecioUnitario { get; init; }
    public decimal Subtotal { get; init; }
}
