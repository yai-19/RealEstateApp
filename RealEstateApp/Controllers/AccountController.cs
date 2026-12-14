using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.Account;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Account;
using RealEstateApp.Core.Domain.Common.Enums;

namespace RealEstateApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IServicioCuentas _servicioCuentas;

        public AccountController(IServicioCuentas servicioCuentas)
        {
            _servicioCuentas = servicioCuentas;
        }

        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome();
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome();
            }

            if (!ModelState.IsValid)
            {
                vm.TieneError = true;
                vm.Error = "Debe ingresar su correo o nombre de usuario y contraseña.";
                return View(vm);
            }

            var request = new AutenticacionRequest
            {
                Correo = vm.Credencial,
                Clave = vm.Clave
            };

            var response = await _servicioCuentas.AutenticarAsync(request);

            if (response.TieneError)
            {
                vm.TieneError = true;
                vm.Error = response.Error;
                return View(vm);
            }

            if (response.Roles != null && response.Roles.Contains("Desarrollador"))
            {
                await _servicioCuentas.CerrarSesionAsync();
                vm.TieneError = true;
                vm.Error = "Los usuarios con rol Desarrollador no tienen acceso a la WebApp. Utilice la API.";
                return View(vm);
            }

            return RedirectToRoleHome(response.Roles);
        }

        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome();
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToRoleHome();
            }

            if (!ModelState.IsValid)
            {
                vm.TieneError = true;
                vm.Error = "Debe completar todos los campos requeridos correctamente.";
                return View(vm);
            }


            if (vm.TipoUsuario != (int)Roles.Cliente && vm.TipoUsuario != (int)Roles.Agente)
            {
                vm.TieneError = true;
                vm.Error = "Solo se permite registrar usuarios de tipo Cliente o Agente.";
                return View(vm);
            }

            string fotoUrl = "";
            if (vm.FotoFile != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(vm.FotoFile.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    vm.TieneError = true;
                    vm.Error = "La imagen de perfil debe ser .jpg o .png.";
                    return View(vm);
                }


                if (vm.FotoFile.Length > 2 * 1024 * 1024)
                {
                    vm.TieneError = true;
                    vm.Error = "La imagen de perfil no debe superar los 2 MB.";
                    return View(vm);
                }

                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "users");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + vm.FotoFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.FotoFile.CopyToAsync(fileStream);
                }
                fotoUrl = "/images/users/" + uniqueFileName;
            }

            var request = new RegistroRequest
            {
                Nombre = vm.Nombre,
                Apellido = vm.Apellido,
                Correo = vm.Correo,
                NombreUsuario = vm.NombreUsuario,
                Clave = vm.Clave,
                ConfirmarClave = vm.ConfirmarClave,
                Telefono = vm.Telefono,
                TipoUsuario = vm.TipoUsuario,
                FotoUrl = fotoUrl
            };

            var origin = Request.Headers["origin"];
            var originString = string.IsNullOrEmpty(origin) ? $"{Request.Scheme}://{Request.Host.Value}" : origin.ToString();

            var response = await _servicioCuentas.RegistrarUsuarioBasicoAsync(request, originString);

            if (response.TieneError)
            {
                vm.TieneError = true;
                vm.Error = response.Error;
                return View(vm);
            }


            return RedirectToAction("Login");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _servicioCuentas.CerrarSesionAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var response = await _servicioCuentas.ConfirmarCuentaAsync(userId, token);
            ViewBag.Message = response;
            return View("ConfirmEmail");
        }

        private IActionResult RedirectToRoleHome(List<string>? userRoles = null)
        {
            if (userRoles == null)
            {
                if (User.IsInRole(Roles.Administrador.ToString())) return RedirectToAction("Index", "Administrador");
                if (User.IsInRole(Roles.Agente.ToString())) return RedirectToAction("Index", "Agente");
                if (User.IsInRole(Roles.Cliente.ToString())) return RedirectToAction("Index", "Client"); 
            }
            else
            {
                if (userRoles.Contains(Roles.Administrador.ToString())) return RedirectToAction("Index", "Administrador");
                if (userRoles.Contains(Roles.Agente.ToString())) return RedirectToAction("Index", "Agente");
                if (userRoles.Contains(Roles.Cliente.ToString())) return RedirectToAction("Index", "Client");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
