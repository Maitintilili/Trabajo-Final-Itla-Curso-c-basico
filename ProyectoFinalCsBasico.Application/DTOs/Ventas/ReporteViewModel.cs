namespace ProyectoFinalCsBasico.Application.DTOs.Ventas;

public sealed class ReporteViewModel
{
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public int StockMaximo { get; set; } = 5;
    public decimal TotalVentas { get; set; }
    public int CantidadVentas { get; set; }
    public List<VentaReporteItemViewModel> Ventas { get; set; } = [];
    public List<ProductoStockBajoViewModel> ProductosBajoStock { get; set; } = [];
    public List<ProductoMasVendidoViewModel> ProductosMasVendidos { get; set; } = [];
    public string? MensajeError { get; set; }
}

public sealed class VentaReporteItemViewModel
{
    public int Id { get; init; }
    public DateTime Fecha { get; init; }
    public string Cliente { get; init; } = string.Empty;
    public string Factura { get; init; } = string.Empty;
    public decimal Total { get; init; }
}

public sealed class ProductoStockBajoViewModel
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public int Stock { get; init; }
    public string Categoria { get; init; } = string.Empty;
}

public sealed class ProductoMasVendidoViewModel
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public int UnidadesVendidas { get; init; }
    public decimal Ingresos { get; init; }
}
