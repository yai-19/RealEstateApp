using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class TipoPropiedadController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
