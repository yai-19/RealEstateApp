using Microsoft.AspNetCore.Mvc;

namespace RealEstateApp.Controllers;

public class AgenteController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Perfil()
    {
        return View();
    }
}
