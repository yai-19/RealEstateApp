using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.TipoPropiedad;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [Authorize]
    public class TipoPropiedadesController : BaseApiController
    {
        private readonly ITipoPropiedadService _tipoPropiedadService;
        private readonly ILogger<TipoPropiedadesController> _logger;

        public TipoPropiedadesController(
            ITipoPropiedadService tipoPropiedadService,
            ILogger<TipoPropiedadesController> logger)
        {
            _tipoPropiedadService = tipoPropiedadService;
            _logger = logger;
        }

        #region Get All

        [HttpGet]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RespuestaTipoPropiedadDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            try
            {
                _logger.LogInformation("Obteniendo listado de tipos de propiedades.");

                var tipos = await _tipoPropiedadService.ObtenerTodosAsync<RespuestaTipoPropiedadDto>();

                if (tipos == null || !tipos.Any())
                    return NoContent();

                return Ok(tipos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tipos de propiedades.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Get By Id

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RespuestaTipoPropiedadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var tipo = await _tipoPropiedadService.ObtenerPorIdAsync<RespuestaTipoPropiedadDto>(id);

                if (tipo == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de propiedad solicitado no existe."
                    });
                }

                return Ok(tipo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tipo de propiedad {Id}.", id);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Create

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CrearTipoPropiedadDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (success, message, id) =
                    await _tipoPropiedadService.CrearAsync(dto);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de propiedad creado correctamente.");

                return CreatedAtAction(nameof(Get),
                    new { id },
                    new
                    {
                        mensaje = "Tipo de propiedad creado correctamente.",
                        id
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando tipo de propiedad.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Update

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ActualizarTipoPropiedadDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existe = await _tipoPropiedadService.ObtenerPorIdAsync<RespuestaTipoPropiedadDto>(id);

                if (existe == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de propiedad solicitado no existe."
                    });
                }

                var (success, message) =
                    await _tipoPropiedadService.ActualizarAsync(id, dto);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de propiedad {Id} actualizado.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando tipo de propiedad.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Delete

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existe = await _tipoPropiedadService.ObtenerPorIdAsync<RespuestaTipoPropiedadDto>(id);

                if (existe == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de propiedad solicitado no existe."
                    });
                }

                var (success, message) =
                    await _tipoPropiedadService.EliminarAsync(id);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de propiedad {Id} eliminado.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando tipo de propiedad.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion
    }
}