using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Infrastructure.Identity.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace RealEstateApp.Infrastructure.Identity.Service
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthService(
            IConfiguration configuration,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _configuration = configuration;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<RespuestaLoginDto?> LoginAsync(SolicitudLoginDto solicitud)
        {
            var usuario = await _userManager.FindByNameAsync(solicitud.Usuario);

            if (usuario == null || !usuario.EstaActivo)
                return null;

            var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, solicitud.Contrasena, false);

            if (!resultado.Succeeded)
                return null;

            var roles = await _userManager.GetRolesAsync(usuario);
            var token = GenerarToken(usuario, roles);

            return new RespuestaLoginDto
            {
                Token = token,
                UsuarioId = usuario.Id,
                Usuario = usuario.UserName!,
                Roles = roles.ToList(),
                Expiracion = DateTime.UtcNow.AddHours(1)
            };
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarDevelopadorAsync(SolicitudRegistroDevelopadorDto solicitud)
        {
            if (await UsuarioExisteAsync(solicitud.Usuario))
                return (false, "El usuario ya existe");

            if (await CorreoExisteAsync(solicitud.Correo))
                return (false, "El correo ya existe");

            var nuevoUsuario = new AppUser
            {
                UserName = solicitud.Usuario,
                Email = solicitud.Correo,
                Nombre = solicitud.Usuario,
                Apellido = solicitud.Usuario,
                EstaActivo = solicitud.Activo
            };

            var resultado = await _userManager.CreateAsync(nuevoUsuario, solicitud.Contrasena);

            if (!resultado.Succeeded)
                return (false, string.Join(", ", resultado.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(nuevoUsuario, "Desarrollador");

            return (true, "Desarrollador registrado exitosamente");
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarAdminAsync(SolicitudRegistroAdminDto solicitud)
        {
            if (await UsuarioExisteAsync(solicitud.Usuario))
                return (false, "El usuario ya existe");

            if (await CorreoExisteAsync(solicitud.Correo))
                return (false, "El correo ya existe");

            var nuevoUsuario = new AppUser
            {
                UserName = solicitud.Usuario,
                Email = solicitud.Correo,
                Nombre = solicitud.Usuario,
                Apellido = solicitud.Usuario,
                EstaActivo = solicitud.Activo
            };

            var resultado = await _userManager.CreateAsync(nuevoUsuario, solicitud.Contrasena);

            if (!resultado.Succeeded)
                return (false, string.Join(", ", resultado.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(nuevoUsuario, "Administrador");

            return (true, "Administrador registrado exitosamente");
        }

        public async Task<bool> UsuarioExisteAsync(string usuario)
        {
            return await _userManager.FindByNameAsync(usuario) != null;
        }

        public async Task<bool> CorreoExisteAsync(string correo)
        {
            return await _userManager.FindByEmailAsync(correo) != null;
        }

        private string GenerarToken(AppUser usuario, IList<string> roles)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id),
            new Claim(ClaimTypes.Name, usuario.UserName!),
            new Claim(ClaimTypes.Email, usuario.Email!),
            new Claim("Nombre", usuario.Nombre),
            new Claim("Apellido", usuario.Apellido)
        };

            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}


