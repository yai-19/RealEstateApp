using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.TipoPropiedad;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class TipoPropiedadController : Controller
{
    private readonly ITipoPropiedadService _tipoPropiedadService;

    public TipoPropiedadController(ITipoPropiedadService tipoPropiedadService)
    {
        _tipoPropiedadService = tipoPropiedadService;
    }

    public async Task<IActionResult> Index() => await Mantenimiento();

    public async Task<IActionResult> Mantenimiento()
    {
        var tipos = await _tipoPropiedadService.ObtenerTodosAsync<MantenimientoTipoPropiedadVm>();
        return View("Mantenimiento", tipos);
    }

    public IActionResult Crear() => View(new MantenimientoTipoPropiedadVm());

    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoTipoPropiedadVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new CrearTipoPropiedadDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _tipoPropiedadService.CrearAsync(dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Tipo de propiedad creado con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var tipo = await _tipoPropiedadService.ObtenerPorIdAsync<MantenimientoTipoPropiedadVm>(id);
        if (tipo == null) return NotFound();
        return View(tipo);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(MantenimientoTipoPropiedadVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new ActualizarTipoPropiedadDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _tipoPropiedadService.ActualizarAsync(model.Id, dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Tipo de propiedad actualizado con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var res = await _tipoPropiedadService.EliminarAsync(id);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Mantenimiento));
    }
}
