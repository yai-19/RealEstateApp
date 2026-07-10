
using RealEstateApp.Core.Application.Dtos;

namespace RealEstateApp.Core.Application.Interfaces
{
    public interface IAccountService
    {
        //Task<RespuestaLogin?> LoginAsync(SolicitudLogin solicitud);
        //Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopador solicitud);
        //Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdmin solicitud);
        //Task<bool> UsuarioExisteAsync(string usuario);
        //Task<bool> CorreoExisteAsync(string correo);
        Task<List<AgenteDto>> GetAllAgentesAsync();
    }
}
