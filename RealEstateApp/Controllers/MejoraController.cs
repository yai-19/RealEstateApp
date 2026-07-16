using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Mejora;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class MejoraController : Controller
{
    private readonly IMejoraService _mejoraService;

    public MejoraController(IMejoraService mejoraService)
    {
        _mejoraService = mejoraService;
    }

    public async Task<IActionResult> Mantenimiento()
    {
        var mejoras = await _mejoraService.ObtenerTodosAsync<MantenimientoMejoraVm>();
        return View(mejoras);
    }

    public IActionResult Crear() => View(new MantenimientoMejoraVm());

    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoMejoraVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new CrearMejoraDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _mejoraService.CrearAsync(dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Mejora creada con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var mejora = await _mejoraService.ObtenerPorIdAsync<MantenimientoMejoraVm>(id);
        if (mejora == null) return NotFound();
        return View(mejora);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(MantenimientoMejoraVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new ActualizarMejoraDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _mejoraService.ActualizarAsync(model.Id, dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Mejora actualizada con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var res = await _mejoraService.EliminarAsync(id);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Mantenimiento));
    }
}
