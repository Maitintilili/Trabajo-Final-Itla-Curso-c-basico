namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int ClienteId { get; set; }

        public decimal Total { get; set; }

        public bool Anulada { get; set; }

        public DateTime? FechaAnulacion { get; set; }

        public List<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();

        public Factura? Factura { get; set; }
    }
}
