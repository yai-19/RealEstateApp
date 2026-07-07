namespace RealEstateApp.Core.Application.Dtos.Account
{
    public class RegistroRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string ConfirmarClave { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public int TipoUsuario { get; set; } // Enums.Roles
    }
}
