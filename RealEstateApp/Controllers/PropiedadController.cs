using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Dtos.TipoPropiedad;
using RealEstateApp.Core.Application.Dtos.TipoVenta;
using System.Security.Claims;
using System.IO;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Agente")]
public class PropiedadController : Controller
{
    private readonly IPropiedadService _propiedadService;
    private readonly IOfertaService _ofertaService;
    private readonly ITipoPropiedadService _tipoPropiedadService;
    private readonly ITipoVentaService _tipoVentaService;
    private readonly IMejoraService _mejoraService;
    private readonly IAccountService _accountService;
    private readonly IMensajeService _mensajeService;

    public PropiedadController(
        IPropiedadService propiedadService,
        IOfertaService ofertaService,
        ITipoPropiedadService tipoPropiedadService,
        ITipoVentaService tipoVentaService,
        IMejoraService mejoraService,
        IAccountService accountService,
        IMensajeService mensajeService)
    {
        _propiedadService = propiedadService;
        _ofertaService = ofertaService;
        _tipoPropiedadService = tipoPropiedadService;
        _tipoVentaService = tipoVentaService;
        _mejoraService = mejoraService;
        _accountService = accountService;
        _mensajeService = mensajeService;
    }

    public IActionResult Index() => RedirectToAction(nameof(Mantenimiento));

    public async Task<IActionResult> Mantenimiento()
    {
        var agenteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var props = await _propiedadService.GetPropertiesByAgentIdAsync(agenteId!);
        var misProps = props.Where(p => p.Estado == "Disponible").ToList();
        return View(misProps);
    }

    public async Task<IActionResult> Crear()
    {
        ViewBag.TiposPropiedad = await _tipoPropiedadService.ObtenerTodosAsync<RespuestaTipoPropiedadDto>();
        ViewBag.TiposVenta = await _tipoVentaService.ObtenerTodosAsync<RespuestaTipoVentaDto>();
        ViewBag.Mejoras = await _mejoraService.ObtenerTodosAsync<MantenimientoMejoraVm>();
        return View(new MantenimientoPropiedadVm());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoPropiedadVm model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.TiposPropiedad = await _tipoPropiedadService.ObtenerTodosAsync<RespuestaTipoPropiedadDto>();
            ViewBag.TiposVenta = await _tipoVentaService.ObtenerTodosAsync<RespuestaTipoVentaDto>();
            ViewBag.Mejoras = await _mejoraService.ObtenerTodosAsync<MantenimientoMejoraVm>();
            return View(model);
        }

        var random = new Random();
        string codigo;
        do
        {
            codigo = random.Next(100000, 999999).ToString();
        } while (await _propiedadService.CodigoExisteAsync(codigo));

        var agenteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var dto = new CrearPropiedadDto
        {
            Precio = model.Precio,
            Descripcion = model.Descripcion,
            Tamano = model.Tamano,
            CantidadHabitaciones = model.CantidadHabitaciones,
            CantidadBanos = model.CantidadBanos,
            IdTipoPropiedad = model.TipoPropiedadId,
            IdTipoVenta = model.TipoVentaId,
            IdAgente = agenteId!,
            Codigo = codigo
        };

        var result = await _propiedadService.CrearAsync(dto);
        if (!result.Exito)
        {
            ViewBag.TiposPropiedad = await _tipoPropiedadService.ObtenerTodosAsync<RespuestaTipoPropiedadDto>();
            ViewBag.TiposVenta = await _tipoVentaService.ObtenerTodosAsync<RespuestaTipoVentaDto>();
            ViewBag.Mejoras = await _mejoraService.ObtenerTodosAsync<MantenimientoMejoraVm>();
            ModelState.AddModelError("", result.Mensaje);
            return View(model);
        }

        if (result.Id.HasValue)
        {
            if (model.MejorasIds != null && model.MejorasIds.Count > 0)
            {
                await _propiedadService.AgregarMejorasAsync(result.Id.Value, model.MejorasIds);
            }

            if (model.ImagenesFiles != null && model.ImagenesFiles.Count > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "propiedades", codigo);
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                var imgUrls = new List<string>();
                int contador = 1;
                foreach (var archivo in model.ImagenesFiles.Take(4))
                {
                    var extension = Path.GetExtension(archivo.FileName);
                    var fileName = $"img_{contador}{extension}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }
                    imgUrls.Add($"/uploads/propiedades/{codigo}/{fileName}");
                    contador++;
                }
                await _propiedadService.AgregarImagenesAsync(result.Id.Value, imgUrls);
            }
        }

        TempData["Message"] = "Propiedad creada exitosamente.";
        return RedirectToAction(nameof(Mantenimiento));
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var propiedad = await _propiedadService.ObtenerPorIdAsync<RespuestaPropiedadDto>(id);
        if (propiedad == null) return NotFound();

        if (propiedad.Estado == "Vendida")
        {
            TempData["Error"] = "No puedes eliminar una propiedad que ya ha sido vendida.";
            return RedirectToAction(nameof(Mantenimiento));
        }

        var res = await _propiedadService.EliminarAsync(id);
        
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "propiedades", propiedad.Codigo);
        if (Directory.Exists(uploadPath)) Directory.Delete(uploadPath, true);

        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Mantenimiento));
    }
    
    public async Task<IActionResult> Ofertas(int propiedadId)
    {
        var ofertas = await _ofertaService.ObtenerOfertasPorPropiedadIdAsync(propiedadId);
        var clientes = await _accountService.GetUsersByRoleAsync("Cliente");
        ViewBag.ClientesMap = clientes.ToDictionary(c => c.Id, c => c);
        
        var todosMensajes = await _mensajeService.ObtenerTodosAsync<RealEstateApp.Core.Domain.Entities.Mensaje>();
        var mensajesPropiedad = todosMensajes.Where(m => m.PropiedadId == propiedadId).ToList();

        var mensajesMap = new Dictionary<string, string>();
        foreach (var c in clientes)
        {
            var ultimoMsg = mensajesPropiedad
                .Where(m => string.Equals(m.RemitenteId, c.Id, StringComparison.OrdinalIgnoreCase) || 
                            string.Equals(m.DestinatarioId, c.Id, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.Fecha)
                .FirstOrDefault();

            if (ultimoMsg != null)
            {
                mensajesMap[c.Id] = ultimoMsg.Contenido;
            }
        }
        ViewBag.MensajesMap = mensajesMap;
        ViewBag.PropiedadId = propiedadId;
        return View(ofertas);
    }

    [HttpPost]
    public async Task<IActionResult> AceptarOferta(int ofertaId, int propiedadId)
    {
        var res = await _ofertaService.AceptarOfertaAsync(ofertaId);
        if (!res.Exito)
        {
            TempData["Error"] = res.Mensaje;
        }
        else
        {
            TempData["Message"] = res.Mensaje;
        }
        return RedirectToAction(nameof(Ofertas), new { propiedadId });
    }

    [HttpPost]
    public async Task<IActionResult> RechazarOferta(int ofertaId, int propiedadId)
    {
        var res = await _ofertaService.RechazarOfertaAsync(ofertaId);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Ofertas), new { propiedadId });
    }
}
