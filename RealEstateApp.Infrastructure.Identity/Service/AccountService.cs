using Microsoft.AspNetCore.Identity;
using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Infrastructure.Identity.Service;
using RealEstateApp.Infrastructure.Identity.Entities;

namespace RealEstateApp.Infrastructure.Identity.Services;

public class AccountService : IAccountService
{
    private readonly AuthService _authService;
    private readonly UserManager<AppUser> _userManager;

    public AccountService(AuthService authService, UserManager<AppUser> userManager)
    {
        _authService = authService;
        _userManager = userManager;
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

    public async Task<List<AgenteDto>> GetAllAgentesAsync()
    {
        var agentesDto = new List<AgenteDto>();

        var usuariosAgentes = await _userManager.GetUsersInRoleAsync("Agente");

        foreach (var usuario in usuariosAgentes)
        {
            agentesDto.Add(new AgenteDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Estado = usuario.EstaActivo,
                CantidadPropiedades = 0
            });
        }

        return agentesDto;
    }
}