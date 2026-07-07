namespace RealEstateApp.Core.Application.Dtos.Account
{
    public class AutenticacionRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }
}
