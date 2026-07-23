using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Account;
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
        Task<List<RespuestaUsuarioDto>> GetUsersByRoleAsync(string roleName);
        Task<RespuestaUsuarioDto?> GetUserByIdAsync(string id);
        Task<(bool Exito, string Mensaje)> ChangeUserStatusAsync(string id, bool status);
        Task<(bool Exito, string Mensaje)> DeleteAgentCascadeAsync(string id);
        Task<(bool Exito, string Mensaje)> DeleteClientCascadeAsync(string id);
        Task<(bool Exito, string Mensaje)> UpdateAdminOrDeveloperAsync(string id, SolicitudRegistroAdminDto dto);
        Task<(bool Exito, string Mensaje)> UpdateAgentProfileAsync(string id, string nombre, string apellido, string telefono, string? imgUrl);
        
    }
}
