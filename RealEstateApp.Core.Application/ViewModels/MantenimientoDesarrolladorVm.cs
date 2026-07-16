using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Application.ViewModels;

public class MantenimientoDesarrolladorVm
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es requerido.")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es requerida.")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es requerido.")]
    [EmailAddress(ErrorMessage = "Debe ingresar una dirección de correo válida.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es requerido.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Contrasena { get; set; }

    [DataType(DataType.Password)]
    [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden.")]
    public string? ConfirmarContrasena { get; set; }
    
    public bool EstaActivo { get; set; }
}
