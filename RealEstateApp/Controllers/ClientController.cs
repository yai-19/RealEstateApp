using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Core.Application.ViewModels.Propiedades;
using System.Security.Claims;
using RealEstateApp.Core.Domain.Entities;
using RealEstateApp.Core.Domain.Common.Enums;

namespace RealEstateApp.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class ClientController : Controller
    {
        private readonly IPropiedadService _propiedadService;
        private readonly IPropiedadFavoritaService _propiedadFavoritaService;
        private readonly ITipoPropiedadService _tipoPropiedadService;
        private readonly IMensajeService _mensajeService;
        private readonly IOfertaService _ofertaService;
        private readonly IAgentService _agentService;

        public ClientController(IPropiedadService propiedadService, IPropiedadFavoritaService propiedadFavoritaService, ITipoPropiedadService tipoPropiedadService, IMensajeService mensajeService, IOfertaService ofertaService, IAgentService agentService)
        {
            _propiedadService = propiedadService;
            _propiedadFavoritaService = propiedadFavoritaService;
            _tipoPropiedadService = tipoPropiedadService;
            _mensajeService = mensajeService;
            _ofertaService = ofertaService;
            _agentService = agentService;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

        public async Task<IActionResult> Index(PropertyFilterViewModel filters)
        {
            ViewBag.TiposPropiedades = await _tipoPropiedadService.ObtenerTodosAsync<RealEstateApp.Core.Application.ViewModels.MantenimientoTipoPropiedadVm>();
            var properties = await _propiedadService.GetAllWithFiltersAsync(filters ?? new PropertyFilterViewModel());
            

            properties = properties.Where(p => p.Estado == "Disponible").ToList();

            ViewBag.Filters = filters ?? new PropertyFilterViewModel();
            ViewBag.Favorites = (await _propiedadFavoritaService.GetFavoritesByUserIdAsync(GetUserId())).Select(p => p.Id).ToList();
            
            var todasOfertas = await _ofertaService.ObtenerTodosAsync<RealEstateApp.Core.Domain.Entities.Oferta>();
            ViewBag.OfertasCliente = todasOfertas.Where(o => o.ClienteId == GetUserId()).ToList();
            
            return View(properties);
        }

        public async Task<IActionResult> MyProperties()
        {
            var properties = await _propiedadFavoritaService.GetFavoritesByUserIdAsync(GetUserId());
            properties = properties.Where(p => p.Estado == "Disponible").ToList();
            return View(properties);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int propertyId, string? returnUrl = null)
        {
            await _propiedadFavoritaService.ToggleFavoriteAsync(propertyId, GetUserId());
            if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _propiedadService.GetDetailsByIdAsync(id);
            if (property == null || property.Estado != "Disponible") return RedirectToAction("Index");

            var userId = GetUserId();
            ViewBag.Mensajes = await _mensajeService.GetByPropiedadYClienteAsync(id, userId);
            
            var ofertas = await _ofertaService.GetByPropiedadIdAsync(id);
            ViewBag.Ofertas = ofertas.Where(o => o.ClienteId == userId).ToList();

            ViewBag.Agente = await _agentService.GetAgentByIdAsync(property.AgenteId);
            ViewBag.UserId = userId;

            return View(property);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int propertyId, string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                TempData["Error"] = "El mensaje no puede estar vacío.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            var property = await _propiedadService.GetDetailsByIdAsync(propertyId);
            if (property == null) return RedirectToAction("Index");

            await _mensajeService.CrearAsync(new Mensaje
            {
                Contenido = mensaje,
                Fecha = DateTime.Now,
                RemitenteId = GetUserId(),
                DestinatarioId = property.AgenteId,
                PropiedadId = propertyId
            });
            return RedirectToAction("PropertyDetails", new { id = propertyId });
        }

        [HttpPost]
        public async Task<IActionResult> MakeOffer(int propertyId, decimal monto)
        {
            if (monto <= 0)
            {
                TempData["Error"] = "El monto de la oferta debe ser mayor a 0.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            var property = await _propiedadService.GetDetailsByIdAsync(propertyId);
            if (property == null || property.Estado != "Disponible")
            {
                TempData["Error"] = "Esta propiedad ya no está disponible.";
                return RedirectToAction("Index");
            }

            var userId = GetUserId();
            var ofertas = await _ofertaService.GetByPropiedadIdAsync(propertyId);
            var existePendiente = ofertas.Any(o => o.ClienteId == userId && o.Estado == EstadoOferta.Pendiente);

            if (existePendiente)
            {
                TempData["Error"] = "Ya tienes una oferta pendiente para esta propiedad.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            var existeAceptada = ofertas.Any(o => o.Estado == EstadoOferta.Aceptada);
            if (existeAceptada)
            {
                TempData["Error"] = "Esta propiedad ya tiene una oferta aceptada. No se pueden realizar más ofertas.";
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            await _ofertaService.CrearAsync(new Oferta
            {
                Monto = monto,
                Fecha = DateTime.Now,
                Estado = EstadoOferta.Pendiente,
                ClienteId = userId,
                PropiedadId = propertyId
            });
            TempData["Success"] = "Oferta realizada con éxito.";
            return RedirectToAction("PropertyDetails", new { id = propertyId });
        }
    }
}
