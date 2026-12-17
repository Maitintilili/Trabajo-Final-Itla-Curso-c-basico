namespace ProyectoFinalCsBasico.Application.DTOs.Facturas;

public class FacturaDetalleViewModel
{
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class FacturaViewModel
{
    public bool Anulada { get; set; }
    public int FacturaId { get; set; }
    public int VentaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }

    // Datos del negocio (puedes ajustarlos al negocio que eligieron)
    public string NombreNegocio { get; set; } = "Colmado El Progreso";
    public string RncNegocio { get; set; } = "101-00000-1";
    public string DireccionNegocio { get; set; } = "Calle Principal #123, Santo Domingo";
    public string TelefonoNegocio { get; set; } = "(809) 555-0199";

    // Datos del cliente
    public string ClienteNombre { get; set; } = string.Empty;
    public string ClienteDocumento { get; set; } = string.Empty; // Cédula o RNC
    public string? ClienteTelefono { get; set; }
    public string? ClienteCorreo { get; set; }

    // Líneas y total
    public List<FacturaDetalleViewModel> Detalles { get; set; } = new();
    public decimal Total { get; set; }
}
