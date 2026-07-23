using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using System.Security.Claims;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class AdministradorController : Controller
{
    private readonly IAccountService _accountService;
    private readonly IPropiedadService _propiedadService;

    public AdministradorController(IAccountService accountService, IPropiedadService propiedadService)
    {
        _accountService = accountService;
        _propiedadService = propiedadService;
    }

    public async Task<IActionResult> Index()
    {
        var propiedades = await _propiedadService.ObtenerTodosAsync<RealEstateApp.Core.Application.Dtos.Propiedad.RespuestaPropiedadDto>();
        var agentes = await _accountService.GetAllAgentesAsync();
        var clientes = await _accountService.GetUsersByRoleAsync("Cliente");
        var desarrolladores = await _accountService.GetUsersByRoleAsync("Desarrollador");

        var model = new IndicadoresAdminVm
        {
            PropiedadesDisponibles = propiedades.Count(p => p.Estado == "Disponible"),
            PropiedadesVendidas = propiedades.Count(p => p.Estado == "Vendida"),
            AgentesActivos = agentes.Count(a => a.Estado),
            AgentesInactivos = agentes.Count(a => !a.Estado),
            ClientesActivos = clientes.Count(c => c.EstaActivo),
            ClientesInactivos = clientes.Count(c => !c.EstaActivo),
            DesarrolladoresActivos = desarrolladores.Count(d => d.EstaActivo),
            DesarrolladoresInactivos = desarrolladores.Count(d => !d.EstaActivo)
        };

        return View(model);
    }

    public async Task<IActionResult> Agentes()
    {
        var agentes = await _accountService.GetAllAgentesAsync();
        return View(agentes);
    }

    public async Task<IActionResult> CambiarEstadoAgente(string id, bool estado)
    {
        var res = await _accountService.ChangeUserStatusAsync(id, estado);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Agentes));
    }

    [HttpPost]
    public async Task<IActionResult> EliminarAgente(string id)
    {
        var res = await _accountService.DeleteAgentCascadeAsync(id);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Agentes));
    }

    public async Task<IActionResult> Clientes()
    {
        var clientes = await _accountService.GetUsersByRoleAsync("Cliente");
        return View(clientes);
    }

    public async Task<IActionResult> CambiarEstadoCliente(string id, bool estado)
    {
        var res = await _accountService.ChangeUserStatusAsync(id, estado);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Clientes));
    }

    [HttpPost]
    public async Task<IActionResult> EliminarCliente(string id)
    {
        var res = await _accountService.DeleteClientCascadeAsync(id);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Clientes));
    }

    public async Task<IActionResult> ListarAdministradores()
    {
        var admins = await _accountService.GetUsersByRoleAsync("Administrador");
        return View(admins);
    }

    public IActionResult CrearAdministrador() => View(new MantenimientoAdministradorVm());

    [HttpPost]
    public async Task<IActionResult> CrearAdministrador(MantenimientoAdministradorVm model)
    {
        if (!ModelState.IsValid) return View(model);
        
        var solicitud = new SolicitudRegistroAdminDto
        {
            Usuario = model.NombreUsuario,
            Correo = model.Correo,
            Contrasena = model.Contrasena ?? "",
            ConfirmarContrasena = model.ConfirmarContrasena ?? "",
            Activo = model.EstaActivo
        };

        var res = await _accountService.RegistrarAdminAsync(solicitud);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Administrador creado exitosamente";
        return RedirectToAction(nameof(ListarAdministradores));
    }

    public async Task<IActionResult> EditarAdministrador(string id)
    {
        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentAdminId == id)
        {
            TempData["Error"] = "No puedes editar tu propio usuario desde el mantenimiento.";
            return RedirectToAction(nameof(ListarAdministradores));
        }

        var user = await _accountService.GetUserByIdAsync(id);
        if (user == null) return NotFound();

        var model = new MantenimientoAdministradorVm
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
    public async Task<IActionResult> EditarAdministrador(MantenimientoAdministradorVm model)
    {
        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentAdminId == model.Id)
        {
            TempData["Error"] = "No puedes editar tu propio usuario.";
            return RedirectToAction(nameof(ListarAdministradores));
        }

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

        TempData["Message"] = "Administrador actualizado correctamente";
        return RedirectToAction(nameof(ListarAdministradores));
    }

    public async Task<IActionResult> CambiarEstadoAdministrador(string id, bool estado)
    {
        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentAdminId == id)
        {
            TempData["Error"] = "No puedes inactivarte a ti mismo.";
            return RedirectToAction(nameof(ListarAdministradores));
        }

        var res = await _accountService.ChangeUserStatusAsync(id, estado);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(ListarAdministradores));
    }
}
