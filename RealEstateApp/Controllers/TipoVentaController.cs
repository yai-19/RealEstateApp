using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.TipoVenta;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class TipoVentaController : Controller
{
    private readonly ITipoVentaService _tipoVentaService;

    public TipoVentaController(ITipoVentaService tipoVentaService)
    {
        _tipoVentaService = tipoVentaService;
    }

    public async Task<IActionResult> Index() => await Mantenimiento();

    public async Task<IActionResult> Mantenimiento()
    {
        var tipos = await _tipoVentaService.ObtenerTodosAsync<MantenimientoTipoVentaVm>();
        return View("Mantenimiento", tipos);
    }

    public IActionResult Crear() => View(new MantenimientoTipoVentaVm());

    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoTipoVentaVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new CrearTipoVentaDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _tipoVentaService.CrearAsync(dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Tipo de venta creado con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var tipo = await _tipoVentaService.ObtenerPorIdAsync<MantenimientoTipoVentaVm>(id);
        if (tipo == null) return NotFound();
        return View(tipo);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(MantenimientoTipoVentaVm model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new ActualizarTipoVentaDto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        var res = await _tipoVentaService.ActualizarAsync(model.Id, dto);
        if (!res.Exito)
        {
            ModelState.AddModelError("", res.Mensaje);
            return View(model);
        }

        TempData["Message"] = "Tipo de venta actualizado con éxito";
        return RedirectToAction(nameof(Mantenimiento));
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var res = await _tipoVentaService.EliminarAsync(id);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Mantenimiento));
    }
}
