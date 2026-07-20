using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.Interfaces.Services;

namespace RealEstateApp.Controllers
{
    public class AgentController : Controller
    {
        private readonly IAgentService _agentService;
        private readonly IPropiedadService _propiedadService;

        public AgentController(IAgentService agentService, IPropiedadService propiedadService)
        {
            _agentService = agentService;
            _propiedadService = propiedadService;
        }

        public async Task<IActionResult> Index(string? nombreAgente)
        {
            ViewBag.NombreAgente = nombreAgente;
            var agents = await _agentService.GetAllActiveAgentsAsync(nombreAgente);
            return View(agents);
        }

        public async Task<IActionResult> AgentProperties(string agentId)
        {
            var agent = await _agentService.GetAgentByIdAsync(agentId);
            if (agent == null || !agent.EsActivo) return RedirectToAction("Index");

            var properties = await _propiedadService.GetPropertiesByAgentIdAsync(agentId);
            properties = properties.Where(p => p.Estado == "Disponible").ToList();

            ViewBag.Agent = agent;
            return View(properties);
        }
    }
}
