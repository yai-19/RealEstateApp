using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateApp.Controllers;

[Authorize(Roles = "Desarrollador")]
public class DesarrolladorController : Controller
{
    public IActionResult Mantenimiento()
    {
        return View();
    }
}
