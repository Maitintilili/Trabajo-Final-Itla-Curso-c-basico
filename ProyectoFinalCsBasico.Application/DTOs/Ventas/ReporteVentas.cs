namespace ProyectoFinalCsBasico.Application.DTOs.Ventas;

public record ProductoReporte(string Nombre, long Cantidad);
public record ReporteVentas(DateTime? Desde, DateTime? Hasta, List<VentaListadoViewModel> Ventas,
    List<ProductoReporte> MasVendidos, List<ProductoReporte> PocoStock);
