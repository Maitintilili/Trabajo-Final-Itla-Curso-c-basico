using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalCsBasico.Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede exceder 120 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [RegularExpression(@"-?[1-9]\d*", ErrorMessage = "Seleccione una categoría.")]
        public int CategoriaId { get; set; }

        public Categoria Categoria { get; set; } = null!;
    }
}
