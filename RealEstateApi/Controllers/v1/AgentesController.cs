using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Interfaces;
using RealEstateApp.Infrastructure.Identity.Entities;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [Authorize]
    public class AgentesController : BaseApiController
    {
        private readonly IAccountService _accountService;
        private readonly IPropiedadService _propiedadService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AgentesController> _logger;

        public AgentesController(
            IAccountService accountService,
            IPropiedadService propiedadService,
            UserManager<AppUser> userManager,
            ILogger<AgentesController> logger)
        {
            _accountService = accountService;
            _propiedadService = propiedadService;
            _userManager = userManager;
            _logger = logger;
        }

        #region Get All

        [HttpGet]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AgenteDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            try
            {
                _logger.LogInformation("Obteniendo listado de agentes.");

                var agentes = await _accountService.GetAllAgentesAsync();

                if (agentes == null || !agentes.Any())
                    return NoContent();

                return Ok(agentes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo agentes.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion
        #region Get By Id

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AgenteDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                _logger.LogInformation("Obteniendo agente con Id: {Id}", id);

                var usuario = await _userManager.FindByIdAsync(id);

                if (usuario == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El agente solicitado no existe."
                    });
                }

                var esAgente = await _userManager.IsInRoleAsync(usuario, "Agente");

                if (!esAgente)
                {
                    return NotFound(new
                    {
                        mensaje = "El usuario indicado no corresponde a un agente."
                    });
                }

                var propiedades = await _propiedadService.ObtenerTodosAsync<RespuestaPropiedadDto>();

                var cantidadPropiedades = propiedades?
                    .Count(x => x.IdAgente == usuario.Id) ?? 0;

                var agente = new AgenteDto
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Estado = usuario.EstaActivo,
                    CantidadPropiedades = cantidadPropiedades
                };

                return Ok(agente);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error obteniendo agente {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion
        #region Get Agent Properties

        [HttpGet("{id}/propiedades")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RespuestaPropiedadDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAgentePropiedades(string id)
        {
            try
            {
                _logger.LogInformation("Obteniendo propiedades del agente {Id}.", id);

                var usuario = await _userManager.FindByIdAsync(id);

                if (usuario == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El agente solicitado no existe."
                    });
                }

                var esAgente = await _userManager.IsInRoleAsync(usuario, "Agente");

                if (!esAgente)
                {
                    return NotFound(new
                    {
                        mensaje = "El usuario indicado no corresponde a un agente."
                    });
                }

                var propiedades = await _propiedadService.ObtenerTodosAsync<RespuestaPropiedadDto>();

                var propiedadesAgente = propiedades
                    .Where(x => x.IdAgente == usuario.Id)
                    .ToList();

                if (!propiedadesAgente.Any())
                {
                    return NoContent();
                }

                return Ok(propiedadesAgente);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error obteniendo propiedades del agente {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion
        #region Change Status

        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeStatus(
            string id,
            [FromBody] ChangeStatusDto dto)
        {
            try
            {
                _logger.LogInformation("Actualizando estado del agente {Id}.", id);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var usuario = await _userManager.FindByIdAsync(id);

                if (usuario == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El agente solicitado no existe."
                    });
                }

                var esAgente = await _userManager.IsInRoleAsync(usuario, "Agente");

                if (!esAgente)
                {
                    return BadRequest(new
                    {
                        mensaje = "El usuario indicado no corresponde a un agente."
                    });
                }

                usuario.EstaActivo = dto.Estado;

                var result = await _userManager.UpdateAsync(usuario);

                if (!result.Succeeded)
                {
                    _logger.LogError(
                        "Error actualizando el estado del agente {Id}: {Errors}",
                        id,
                        string.Join(", ", result.Errors.Select(e => e.Description)));

                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            mensaje = "No fue posible actualizar el estado del agente."
                        });
                }

                _logger.LogInformation("Estado del agente {Id} actualizado.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error actualizando el estado del agente {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion
    }
}