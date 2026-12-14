using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Domain.Interfaces;
using RealEstateApp.Infrastructure.Identity.Entities;
using RealEstateApp.Infrastructure.Identity.Service;
using System.IO;

namespace RealEstateApp.Infrastructure.Identity.Services;

public class AccountService : IAccountService
{
    private readonly AuthService _authService;
    private readonly UserManager<AppUser> _userManager;
    private readonly IPropiedadService _propiedadService;
    private readonly IPropiedadRepository _propiedadRepository;

    public AccountService(
        AuthService authService,
        UserManager<AppUser> userManager,
        IPropiedadService propiedadService,
        IPropiedadRepository propiedadRepository)  
    {
        _authService = authService;
        _userManager = userManager;
        _propiedadService = propiedadService;
        _propiedadRepository = propiedadRepository;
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

    public async Task<List<RespuestaUsuarioDto>> GetUsersByRoleAsync(string roleName)
    {
        var list = new List<RespuestaUsuarioDto>();
        var users = await _userManager.GetUsersInRoleAsync(roleName);
        foreach (var u in users)
        {
            list.Add(new RespuestaUsuarioDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Correo = u.Email ?? "",
                NombreUsuario = u.UserName ?? "",
                EstaActivo = u.EstaActivo
            });
        }
        return list;
    }

    public async Task<RespuestaUsuarioDto?> GetUserByIdAsync(string id)
    {
        var u = await _userManager.FindByIdAsync(id);
        if (u == null) return null;
        return new RespuestaUsuarioDto
        {
            Id = u.Id,
            Nombre = u.Nombre,
            Apellido = u.Apellido,
            Correo = u.Email ?? "",
            NombreUsuario = u.UserName ?? "",
            Telefono = u.PhoneNumber ?? "",
            FotoUrl = u.ImagenPerfil ?? "",
            EstaActivo = u.EstaActivo
        };
    }

    public async Task<(bool Exito, string Mensaje)> ChangeUserStatusAsync(string id, bool status)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return (false, "Usuario no encontrado");

        if (await _userManager.IsInRoleAsync(user, "Administrador") && !status)
        {
            var admins = await _userManager.GetUsersInRoleAsync("Administrador");
            var adminsActivos = admins.Count(a => a.EstaActivo);
            if (adminsActivos <= 1)
                return (false, "Debe existir al menos un administrador activo en el sistema.");
        }

        user.EstaActivo = status;
        await _userManager.UpdateAsync(user);
        return (true, $"El estado del usuario se actualizó a {(status ? "Activo" : "Inactivo")}");
    }

    public async Task<(bool Exito, string Mensaje)> UpdateAdminOrDeveloperAsync(string id, SolicitudRegistroAdminDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return (false, "Usuario no encontrado");

        user.Nombre = dto.Usuario;
        user.Apellido = dto.Usuario;
        user.Email = dto.Correo;
        user.UserName = dto.Usuario;

        if (!string.IsNullOrEmpty(dto.Contrasena))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _userManager.ResetPasswordAsync(user, token, dto.Contrasena);
        }

        await _userManager.UpdateAsync(user);
        return (true, "Usuario actualizado correctamente");
    }

    public async Task<(bool Exito, string Mensaje)> UpdateAgentProfileAsync(string id, string nombre, string apellido, string telefono, string? imgUrl)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return (false, "Agente no encontrado");

        user.Nombre = nombre;
        user.Apellido = apellido;
        user.PhoneNumber = telefono;
        if (!string.IsNullOrEmpty(imgUrl))
        {
            user.ImagenPerfil = imgUrl;
        }

        await _userManager.UpdateAsync(user);
        return (true, "Perfil del agente actualizado correctamente");
    }

    public async Task<(bool Exito, string Mensaje)> DeleteAgentCascadeAsync(string id)
    {
        var agent = await _userManager.FindByIdAsync(id);
        if (agent == null) return (false, "Agente no encontrado");

        var propiedades = await _propiedadRepository.GetByAgenteIdAsync(id);

        foreach (var prop in propiedades)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "propiedades", prop.Codigo);
            if (Directory.Exists(uploadPath))
            {
                try
                {
                    Directory.Delete(uploadPath, true);
                }
                catch (IOException) { }
            }

            await _propiedadRepository.DeleteAsync(prop);
        }

        var result = await _userManager.DeleteAsync(agent);
        if (!result.Succeeded)
            return (false, "Error al eliminar el agente de la base de datos.");

        return (true, "El agente y todas sus propiedades asociadas se eliminaron correctamente.");
    }

    public async Task<(bool Exito, string Mensaje)> DeleteClientCascadeAsync(string id)
    {
        var client = await _userManager.FindByIdAsync(id);
        if (client == null) return (false, "Cliente no encontrado");

        var result = await _userManager.DeleteAsync(client);
        if (!result.Succeeded)
            return (false, "Error al eliminar el cliente de la base de datos.");

        return (true, "El cliente ha sido eliminado correctamente.");
    }
}