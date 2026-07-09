using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
//using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Interfaces;
//using RealEstateApp.Infrastructure.Identity;
//using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RealEstateApp.Core.Application.Services
{

    //public class AccountService : IAccountService
    //{
    //    //private readonly UserManager<AppUser> _userManager;
    //    //private readonly SignInManager<AppUser> _signInManager;
    //    private readonly IConfiguration _configuration;
    //    private readonly RoleManager<IdentityRole> _roleManager;

    //    public AccountService(
    //        //UserManager<AppUser> userManager,
    //        //SignInManager<AppUser> signInManager,
    //        IConfiguration configuration,
    //        RoleManager<IdentityRole> roleManager)
    //    {
    //        //_userManager = userManager;
    //        //_signInManager = signInManager;
    //        _configuration = configuration;
    //        _roleManager = roleManager;
    //    }

    //    public async Task<RespuestaLogin?> LoginAsync(SolicitudLogin solicitud)
    //    {
    //        var usuario = await _userManager.FindByNameAsync(solicitud.Usuario);

    //        if (usuario == null || !usuario.IsActive)
    //            return null;

    //        var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, solicitud.Contrasena, false);

    //        if (!resultado.Succeeded)
    //            return null;

    //        var roles = await _userManager.GetRolesAsync(usuario);
    //        var token = GenerarToken(usuario, roles);

    //        return new RespuestaLogin
    //        {
    //            Token = token,
    //            UsuarioId = usuario.Id,
    //            Usuario = usuario.UserName!,
    //            Roles = roles.ToList(),
    //            Expiracion = DateTime.UtcNow.AddHours(1)
    //        };
    //    }

    //    public async Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopador solicitud)
    //    {
    //        if (await UsuarioExisteAsync(solicitud.Usuario))
    //            return (false, "El usuario ya existe");

    //        if (await CorreoExisteAsync(solicitud.Correo))
    //            return (false, "El correo ya existe");

    //        var nuevoUsuario = new AppUser
    //        {
    //            UserName = solicitud.Usuario,
    //            Email = solicitud.Correo,
    //            IsActive = solicitud.Activo
    //        };

    //        var resultado = await _userManager.CreateAsync(nuevoUsuario, solicitud.Contrasena);

    //        if (!resultado.Succeeded)
    //            return (false, string.Join(", ", resultado.Errors.Select(e => e.Description)));

    //        await _userManager.AddToRoleAsync(nuevoUsuario, "Desarrollador");

    //        return (true, "Desarrollador registrado exitosamente");
    //    }

    //    public async Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdmin solicitud)
    //    {
    //        if (await UsuarioExisteAsync(solicitud.Usuario))
    //            return (false, "El usuario ya existe");

    //        if (await CorreoExisteAsync(solicitud.Correo))
    //            return (false, "El correo ya existe");

    //        var nuevoUsuario = new AppUser
    //        {
    //            UserName = solicitud.Usuario,
    //            Email = solicitud.Correo,
    //            IsActive = solicitud.Activo
    //        };

    //        var resultado = await _userManager.CreateAsync(nuevoUsuario, solicitud.Contrasena);

    //        if (!resultado.Succeeded)
    //            return (false, string.Join(", ", resultado.Errors.Select(e => e.Description)));

    //        await _userManager.AddToRoleAsync(nuevoUsuario, "Administrador");

    //        return (true, "Administrador registrado exitosamente");
    //    }

    //    public async Task<bool> UsuarioExisteAsync(string usuario)
    //    {
    //        return await _userManager.FindByNameAsync(usuario) != null;
    //    }

    //    public async Task<bool> CorreoExisteAsync(string correo)
    //    {
    //        return await _userManager.FindByEmailAsync(correo) != null;
    //    }

    //    private string GenerarToken(AppUser usuario, IList<string> roles)
    //    {
    //        var claims = new List<Claim>
    //    {
    //        new Claim(ClaimTypes.NameIdentifier, usuario.Id),
    //        new Claim(ClaimTypes.Name, usuario.UserName!),
    //        new Claim(ClaimTypes.Email, usuario.Email!)
    //    };

    //        foreach (var rol in roles)
    //        {
    //            claims.Add(new Claim(ClaimTypes.Role, rol));
    //        }

    //        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
    //        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    //        var token = new JwtSecurityToken(
    //            issuer: _configuration["Jwt:Issuer"],
    //            audience: _configuration["Jwt:Audience"],
    //            claims: claims,
    //            expires: DateTime.UtcNow.AddHours(1),
    //            signingCredentials: creds);

    //        return new JwtSecurityTokenHandler().WriteToken(token);
    //    }
    //}
}