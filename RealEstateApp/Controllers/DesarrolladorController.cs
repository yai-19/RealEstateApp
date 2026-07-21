using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Cuenta;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class DesarrolladorController : Controller
{
    private readonly IAccountService _accountService;

    public DesarrolladorController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public async Task<IActionResult> Index() => await Mantenimiento();

    public async Task<IActionResult> Mantenimiento()
    {
        var devs = await _accountService.GetUsersByRoleAsync("Desarrollador");
        return View(devs);
    }

    public IActionResult Crear() => View(new MantenimientoDesarrolladorVm());

    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoDesarrolladorVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var solicitud = new SolicitudRegistroDevelopadorDto
        {
            Usuario = model.NombreUsuario,
            Correo = model.Correo,
            Contrasena = model.Contrasena ?? "",
            ConfirmarContrasena = model.ConfirmarContrasena ?? "",
            Activo = model.EstaActivo
        };

        var res = await _accountService.RegistrarDevelopadorAsync(solicitud);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Desarrollador creado exitosamente";
        return RedirectToAction(nameof(Mantenimiento));
    }

    public async Task<IActionResult> Editar(string id)
    {
        var user = await _accountService.GetUserByIdAsync(id);
        if (user == null) return NotFound();

        var model = new MantenimientoDesarrolladorVm
        {
            Id = user.Id,
            Nombre = user.Nombre,
            Apellido = user.Apellido,
            Correo = user.Correo,
            NombreUsuario = user.NombreUsuario
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(MantenimientoDesarrolladorVm model)
    {
        var solicitud = new SolicitudRegistroAdminDto
        {
            Usuario = model.NombreUsuario,
            Correo = model.Correo,
            Contrasena = model.Contrasena ?? "",
            ConfirmarContrasena = model.ConfirmarContrasena ?? "",
            Activo = model.EstaActivo
        };

        var res = await _accountService.UpdateAdminOrDeveloperAsync(model.Id!, solicitud);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Desarrollador actualizado correctamente";
        return RedirectToAction(nameof(Mantenimiento));
    }

    public async Task<IActionResult> CambiarEstado(string id, bool estado)
    {
        var res = await _accountService.ChangeUserStatusAsync(id, estado);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Mantenimiento));
    }
}
