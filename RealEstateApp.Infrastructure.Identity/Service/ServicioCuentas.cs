using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Enums;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Infrastructure.Identity.Entities;
using System.Text;

namespace RealEstateApp.Infrastructure.Identity.Service
{
    public class ServicioCuentas : IServicioCuentas
    {
        private readonly UserManager<UsuarioAplicacion> _userManager;
        private readonly SignInManager<UsuarioAplicacion> _signInManager;

        public ServicioCuentas(UserManager<UsuarioAplicacion> userManager, SignInManager<UsuarioAplicacion> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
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

            var result = await _signInManager.PasswordSignInAsync(user.UserName, request.Clave, false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                response.TieneError = true;
                response.Error = $"Credenciales inválidas para {request.Correo}";
                return response;
            }
            if (!user.EsActivo)
            {
                response.TieneError = true;
                response.Error = $"La cuenta se encuentra inactiva. Comuníquese con un administrador.";
                return response;
            }

            response.Id = user.Id;
            response.Correo = user.Email;
            response.NombreUsuario = user.UserName;
            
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

            var user = new UsuarioAplicacion
            {
                Email = request.Correo,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                UserName = request.NombreUsuario,
                PhoneNumber = request.Telefono,
                FotoPerfil = request.FotoUrl,
                EsActivo = false // Por defecto inactivo según requerimientos
            };

            var result = await _userManager.CreateAsync(user, request.Clave);
            if (result.Succeeded)
            {
                // Asignar rol según el tipo solicitado
                var role = request.TipoUsuario == (int)Roles.Agente ? Roles.Agente.ToString() : Roles.Cliente.ToString();
                await _userManager.AddToRoleAsync(user, role);

                if (role == Roles.Cliente.ToString())
                {
                    // Generar token de activación
                    var verificationUri = await SendVerificationEmailUri(user, origin);
                    // TODO: llamar a IEmailService para enviar verificationUri
                }
            }
            else
            {
                response.TieneError = true;
                response.Error = $"Ocurrió un error al intentar registrar el usuario.";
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

            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                user.EsActivo = true; // Activar el usuario cuando confirma el email
                await _userManager.UpdateAsync(user);
                return $"Cuenta confirmada para {user.Email}. Ya puede iniciar sesión.";
            }
            else
            {
                return $"Ocurrió un error confirmando {user.Email}.";
            }
        }

        private async Task<string> SendVerificationEmailUri(UsuarioAplicacion user, string origin)
        {
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var route = "User/ConfirmEmail";
            var uri = new Uri(string.Concat($"{origin}/", route));
            var verificationUri = QueryHelpers.AddQueryString(uri.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri, "token", code);

            return verificationUri;
        }
    }
}
