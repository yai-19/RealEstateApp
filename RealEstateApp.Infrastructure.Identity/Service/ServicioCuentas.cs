using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Domain.Common.Enums;
using RealEstateApp.Infrastructure.Identity.Entities;
using System.Text;

namespace RealEstateApp.Infrastructure.Identity.Service
{
    public class ServicioCuentas : IServicioCuentas
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;

        public ServicioCuentas(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<AutenticacionResponse> AutenticarAsync(AutenticacionRequest request)
        {
            AutenticacionResponse response = new();

            var user = await _userManager.FindByEmailAsync(request.Correo) ?? await _userManager.FindByNameAsync(request.Correo);

            if (user == null)
            {
                response.TieneError = true;
                response.Error = $"No hay cuentas registradas con {request.Correo}";
                return response;
            }

            if (!user.EstaActivo)
            {
                await _signInManager.SignOutAsync();
                response.TieneError = true;
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains(Roles.Cliente.ToString()))
                {
                    response.Error = "La cuenta se encuentra inactiva. Debe activar su cuenta a través del enlace enviado a su correo electrónico.";
                }
                else
                {
                    response.Error = "La cuenta se encuentra inactiva. Comuníquese con un administrador.";
                }
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName ?? "", request.Clave, false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                response.TieneError = true;
                response.Error = $"Credenciales inválidas para {request.Correo}";
                return response;
            }

            response.Id = user.Id;
            response.Correo = user.Email ?? "";
            response.NombreUsuario = user.UserName ?? "";

            var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
            response.Roles = rolesList.ToList();
            response.EstaVerificado = user.EmailConfirmed;

            return response;
        }

        public async Task CerrarSesionAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegistroResponse> RegistrarUsuarioBasicoAsync(RegistroRequest request, string origin)
        {
            RegistroResponse response = new();
            response.TieneError = false;

            var userWithSameUserName = await _userManager.FindByNameAsync(request.NombreUsuario);
            if (userWithSameUserName != null)
            {
                response.TieneError = true;
                response.Error = $"El nombre de usuario '{request.NombreUsuario}' ya está en uso.";
                return response;
            }

            var userWithSameEmail = await _userManager.FindByEmailAsync(request.Correo);
            if (userWithSameEmail != null)
            {
                response.TieneError = true;
                response.Error = $"El correo '{request.Correo}' ya está registrado.";
                return response;
            }

            var user = new AppUser
            {
                Email = request.Correo,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                UserName = request.NombreUsuario,
                PhoneNumber = request.Telefono,
                ImagenPerfil = request.FotoUrl,
                EstaActivo = false
            };

            var result = await _userManager.CreateAsync(user, request.Clave);
            if (result.Succeeded)
            {
                var role = request.TipoUsuario == (int)Roles.Agente ? Roles.Agente.ToString() : Roles.Cliente.ToString();
                await _userManager.AddToRoleAsync(user, role);

                if (role == Roles.Cliente.ToString())
                {
                    var verificationUri = await SendVerificationEmailUri(user, origin);

                    await _emailService.SendAsync(new RealEstateApp.Core.Application.Dtos.Email.EmailRequest
                    {
                        To = user.Email,
                        Subject = "Active su cuenta de RealEstateApp",
                        Body = $"Hola {user.Nombre},<br/><br/>Su cuenta ha sido creada. Para activarla y poder iniciar sesión, haga clic en el siguiente enlace:<br/><a href=\"{verificationUri}\">Activar Cuenta</a>"
                    });
                }
            }
            else
            {
                response.TieneError = true;
                response.Error = string.Join(" ", result.Errors.Select(e => e.Description));
                return response;
            }

            return response;
        }

        public async Task<string> ConfirmarCuentaAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return "No hay cuentas registradas con este usuario";
            }

            string decodedToken = token;
            try
            {
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            }
            catch { }

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (!result.Succeeded)
            {
                result = await _userManager.ConfirmEmailAsync(user, token);
            }

            user.EmailConfirmed = true;
            user.EstaActivo = true;
            await _userManager.UpdateAsync(user);
            return $"Cuenta confirmada para {user.Email}. Ya puede iniciar sesión.";
        }

        private async Task<string> SendVerificationEmailUri(AppUser user, string origin)
        {
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var route = "Account/ConfirmEmail";

            var originClean = origin.TrimEnd('/');
            var uri = new Uri($"{originClean}/{route}");
            var verificationUri = QueryHelpers.AddQueryString(uri.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri, "token", code);

            return verificationUri;
        }
    }
}
