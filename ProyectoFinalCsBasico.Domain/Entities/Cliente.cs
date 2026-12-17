using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede exceder 120 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula o RNC es obligatoria.")]
        [StringLength(20, ErrorMessage = "La cédula o RNC no puede exceder 20 caracteres.")]
        public string Cedula { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres.")]
        public string? Telefono { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(120, ErrorMessage = "El correo no puede exceder 120 caracteres.")]
        public string? Correo { get; set; } = string.Empty;

        public List<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
