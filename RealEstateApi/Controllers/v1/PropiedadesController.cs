using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.Propiedad;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [Authorize]
    public class PropiedadesController : BaseApiController
    {
        private readonly IPropiedadService _propiedadService;
        private readonly ILogger<PropiedadesController> _logger;

        public PropiedadesController(
            IPropiedadService propiedadService,
            ILogger<PropiedadesController> logger)
        {
            _propiedadService = propiedadService;
            _logger = logger;
        }

        #region Get All

        [HttpGet]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RespuestaPropiedadDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            try
            {
                _logger.LogInformation("Obteniendo listado de propiedades.");

                var propiedades = await _propiedadService.ObtenerTodosAsync<RespuestaPropiedadDto>();

                if (propiedades == null || !propiedades.Any())
                    return NoContent();

                return Ok(propiedades);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo propiedades.");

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
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RespuestaPropiedadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo propiedad {Id}.", id);

                var propiedad = await _propiedadService.ObtenerPorIdAsync<RespuestaPropiedadDto>(id);

                if (propiedad == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La propiedad solicitada no existe."
                    });
                }

                return Ok(propiedad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error obteniendo propiedad {Id}.",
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
        #region Get By Code

        [HttpGet("code/{codigo}")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RespuestaPropiedadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCode(string codigo)
        {
            try
            {
                _logger.LogInformation("Obteniendo propiedad con código {Codigo}.", codigo);

                var propiedades = await _propiedadService.ObtenerTodosAsync<RespuestaPropiedadDto>();

                var propiedad = propiedades
                    .FirstOrDefault(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));

                if (propiedad == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La propiedad solicitada no existe."
                    });
                }

                return Ok(propiedad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error obteniendo propiedad con código {Codigo}.",
                    codigo);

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