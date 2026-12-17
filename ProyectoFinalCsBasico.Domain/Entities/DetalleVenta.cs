namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class DetalleVenta
    {
        public int Id { get; set; }

        public int VentasId { get; set; }

        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }

        public Venta Venta { get; set; } = null!;

        public Producto Producto { get; set; } = null!;

    }
}
