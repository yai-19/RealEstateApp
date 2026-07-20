using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class TipoVentaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
