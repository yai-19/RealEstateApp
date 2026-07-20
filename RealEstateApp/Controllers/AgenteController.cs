using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Agente")]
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
