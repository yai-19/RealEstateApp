namespace RealEstateApp.Core.Application.Dtos.Account
{
    public class AutenticacionResponse
    {
        public string Id { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool EstaVerificado { get; set; }
        public bool TieneError { get; set; }
        public string? Error { get; set; }
    }
}
