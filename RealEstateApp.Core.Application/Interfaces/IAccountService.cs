using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Cuenta;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<RespuestaLoginDto?> LoginAsync(SolicitudLoginDto solicitud);
        Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopadorDto solicitud);
        Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdminDto solicitud);
        Task<bool> UsuarioExisteAsync(string usuario);
        Task<bool> CorreoExisteAsync(string correo);
        Task<List<AgenteDto>> GetAllAgentesAsync();
    }
}
