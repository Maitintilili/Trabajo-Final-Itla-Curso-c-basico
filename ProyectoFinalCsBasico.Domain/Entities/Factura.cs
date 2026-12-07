namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class Factura
    {
        public int id { get; set; }

        public int Numero { get; set; }

        public DateTime Fecha { get; set; }

        public int VentaId { get; set; }

        public decimal Total { get; set; }

        public Venta Venta { get; set; } = null!;
    }
}
