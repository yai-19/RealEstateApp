using System.ComponentModel.DataAnnotations;


namespace RealEstateApp.Core.Application.Dtos.Cuenta
{
    public class SolicitudLoginDto
    {
        public string Usuario { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }
}
