using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RealEstateApp.Core.Application.Interfaces;
using System.Security.Claims;
using System.IO;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Agente")]
public class AgenteController : Controller
{
    private readonly IPropiedadService _propiedadService;
    private readonly IAccountService _accountService;

    public AgenteController(IPropiedadService propiedadService, IAccountService accountService)
    {
        _propiedadService = propiedadService;
        _accountService = accountService;
    }

    public async Task<IActionResult> Index()
    {
        var agenteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var propiedades = await _propiedadService.ObtenerTodosAsync<RealEstateApp.Core.Application.Dtos.Propiedad.RespuestaPropiedadDto>();
        var misPropiedades = propiedades.Where(p => p.IdAgente == agenteId).ToList();
        return View(misPropiedades);
    }

    public async Task<IActionResult> Perfil()
    {
        var agenteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var res = await _accountService.GetUserByIdAsync(agenteId!);
        if (res == null) return NotFound();

        ViewBag.Telefono = res.Telefono; 
        ViewBag.Nombre = res.Nombre;
        ViewBag.Apellido = res.Apellido;
        ViewBag.FotoUrl = res.FotoUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Perfil(string nombre, string apellido, string telefono, IFormFile? foto)
    {
        var agenteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        string? imgUrl = null;

        if (foto != null)
        {
            var extension = Path.GetExtension(foto.FileName);
            var uniqueName = $"{agenteId}{extension}";
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "agentes");

            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            var filePath = Path.Combine(path, uniqueName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }
            imgUrl = $"/uploads/agentes/{uniqueName}";
        }

        var res = await _accountService.UpdateAgentProfileAsync(agenteId!, nombre, apellido, telefono, imgUrl);
        TempData["Message"] = res.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
