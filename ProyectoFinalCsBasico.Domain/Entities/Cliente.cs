namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Cedula { get; set; }

        public string Telefono { get; set; }

        public string Correo { get; set; }

        public List<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
