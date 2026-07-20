using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Propiedades;

namespace RealEstateApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPropiedadService _propiedadService;
        private readonly ITipoPropiedadService _tipoPropiedadService;
        private readonly IAgentService _agentService;

        public HomeController(ILogger<HomeController> logger, IPropiedadService propiedadService, ITipoPropiedadService tipoPropiedadService, IAgentService agentService)
        {
            _logger = logger;
            _propiedadService = propiedadService;
            _tipoPropiedadService = tipoPropiedadService;
            _agentService = agentService;
        }

        public async Task<IActionResult> Index(PropertyFilterViewModel filters)
        {
            ViewBag.TiposPropiedades = await _tipoPropiedadService.ObtenerTodosAsync<RealEstateApp.Core.Application.ViewModels.MantenimientoTipoPropiedadVm>();
            var properties = await _propiedadService.GetAllWithFiltersAsync(filters ?? new PropertyFilterViewModel());
            

            properties = properties.Where(p => p.Estado == "Disponible").ToList();

            ViewBag.Filters = filters ?? new PropertyFilterViewModel();
            return View(properties);
        }

        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _propiedadService.GetDetailsByIdAsync(id);
            if (property == null || property.Estado != "Disponible") return RedirectToAction("Index");
            ViewBag.Agente = await _agentService.GetAgentByIdAsync(property.AgenteId);
            return View(property);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
