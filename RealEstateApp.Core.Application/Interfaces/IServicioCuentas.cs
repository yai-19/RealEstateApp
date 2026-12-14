using RealEstateApp.Core.Application.Dtos.Account;

namespace RealEstateApp.Core.Application.Interfaces.Services
{
    public interface IServicioCuentas
    {
        Task<AutenticacionResponse> AutenticarAsync(AutenticacionRequest request);
        Task<string> ConfirmarCuentaAsync(string userId, string token);
        Task<RegistroResponse> RegistrarUsuarioBasicoAsync(RegistroRequest request, string origin);
        Task CerrarSesionAsync();
    }
}

