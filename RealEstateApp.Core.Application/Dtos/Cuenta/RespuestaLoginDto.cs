
namespace RealEstateApp.Core.Application.Dtos.Cuenta
{
    public class RespuestaLoginDto
    {
        public string Token { get; set; } = null!;
        public string UsuarioId { get; set; } = null!;
        public string Usuario { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
        public DateTime Expiracion { get; set; }
    }
}
