using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Agente")]
public class PropiedadController : Controller
{
    public IActionResult Detalle()
    {
        return View();
    }

    public IActionResult Mantenimiento()
    {
        return View();
    }
}
