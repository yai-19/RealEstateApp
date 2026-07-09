using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Infrastructure.Identity.Service;

namespace RealEstateApp.Infrastructure.Identity.Services;

public class AccountService : IAccountService
{
    private readonly AuthService _authService;

    public AccountService(AuthService authService)
    {
        _authService = authService;
    }

    public async Task<RespuestaLoginDto?> LoginAsync(SolicitudLoginDto solicitud)
    {
        return await _authService.LoginAsync(solicitud);
    }

    public async Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopadorDto solicitud)
    {
        return await _authService.RegistrarDevelopadorAsync(solicitud);
    }

    public async Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdminDto solicitud)
    {
        return await _authService.RegistrarAdminAsync(solicitud);
    }

    public async Task<bool> UsuarioExisteAsync(string usuario)
    {
        return await _authService.UsuarioExisteAsync(usuario);
    }

    public async Task<bool> CorreoExisteAsync(string correo)
    {
        return await _authService.CorreoExisteAsync(correo);
    }
}