using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalCsBasico.Web.Models;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Escribe la contraseña del sistema.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool Recordarme { get; set; }
}
