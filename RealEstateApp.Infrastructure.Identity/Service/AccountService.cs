using Microsoft.AspNetCore.Identity;
using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Infrastructure.Identity.Entities;
using RealEstateApp.Infrastructure.Identity.Service;

namespace RealEstateApp.Infrastructure.Identity.Services;

public class AccountService : IAccountService
{
    private readonly AuthService _authService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IPropiedadService _propiedadService;  

    public AccountService(
        AuthService authService,
        UserManager<AppUser> userManager,
        IPropiedadService propiedadService)  
    {
        _authService = authService;
        _userManager = userManager;
        _propiedadService = propiedadService; 
    }

    public async Task<RespuestaLoginDto?> LoginAsync(SolicitudLoginDto solicitud)
    {
        return await _authService.LoginAsync(solicitud);
    }

    public async Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopadorDto solicitud)
    {
        if (solicitud.Contrasena != solicitud.ConfirmarContrasena)
            return (false, "Las contraseñas no coinciden");

        return await _authService.RegistrarDevelopadorAsync(solicitud);
    }

    public async Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdminDto solicitud)
    {
        if (solicitud.Contrasena != solicitud.ConfirmarContrasena) 
            return (false, "Las contraseñas no coinciden");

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

        var todasLasPropiedades = await _propiedadService.ObtenerTodosAsync<RespuestaPropiedadDto>();

        foreach (var usuario in usuariosAgentes)
        {
            var cantidadPropiedades = todasLasPropiedades.Count(p => p.IdAgente == usuario.Id);

            agentesDto.Add(new AgenteDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Estado = usuario.EstaActivo,
                CantidadPropiedades = cantidadPropiedades
            });
        }

        return agentesDto;
    }
}