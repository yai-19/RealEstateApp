using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Administrador")]
public class AdministradorController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
