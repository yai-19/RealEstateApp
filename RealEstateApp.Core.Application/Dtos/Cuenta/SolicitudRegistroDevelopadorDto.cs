
namespace RealEstateApp.Core.Application.Dtos.Cuenta
{
    public class SolicitudRegistroDevelopadorDto
    {
        public string Usuario { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
        public string ConfirmarContrasena { get; set; } = null!;
        public bool Activo { get; set; } = true;
    }
}
