using System.ComponentModel.DataAnnotations;

namespace RealEstateApp.Core.Application.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo o nombre de usuario es requerido")]
        public string Credencial { get; set; } = string.Empty; // Puede ser correo o usuario

        [Required(ErrorMessage = "La contraseña es requerida")]
        [DataType(DataType.Password)]
        public string Clave { get; set; } = string.Empty;

        public bool TieneError { get; set; }
        public string? Error { get; set; }
    }
}
