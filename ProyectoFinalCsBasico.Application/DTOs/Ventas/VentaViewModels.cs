using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalCsBasico.Application.DTOs.Ventas
{
    public class CrearVentaViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }
        public List<DetalleVentaItemViewModel> Detalles { get; set; } = new();
    }

    public class DetalleVentaItemViewModel
    {
        public int ProductoId { get; set; }
        public string? ProductoNombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }

    public class VentaListadoViewModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public bool Anulada { get; set; }
    }

    public class VentaDetalleViewModel
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteCedula { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public bool Anulada { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public List<DetalleVentaItemViewModel> Detalles { get; set; } = new();
    }
}
