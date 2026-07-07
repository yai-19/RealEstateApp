using Microsoft.AspNetCore.Mvc;

namespace RealEstateApp.Controllers;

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
