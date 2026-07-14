using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.Mejora;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [Authorize]
    public class MejorasController : BaseApiController
    {
        private readonly IMejoraService _mejoraService;
        private readonly ILogger<MejorasController> _logger;

        public MejorasController(
            IMejoraService mejoraService,
            ILogger<MejorasController> logger)
        {
            _mejoraService = mejoraService;
            _logger = logger;
        }

        #region Get All

        [HttpGet]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RespuestaMejoraDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            try
            {
                _logger.LogInformation("Obteniendo listado de mejoras.");

                var mejoras = await _mejoraService.ObtenerTodosAsync<RespuestaMejoraDto>();

                if (mejoras == null || !mejoras.Any())
                    return NoContent();

                return Ok(mejoras);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo mejoras.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Get By Id

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RespuestaMejoraDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var mejora = await _mejoraService.ObtenerPorIdAsync<RespuestaMejoraDto>(id);

                if (mejora == null)
                    return NotFound(new
                    {
                        mensaje = "La mejora solicitada no existe."
                    });

                return Ok(mejora);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo mejora {Id}.", id);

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
        public async Task<IActionResult> Create([FromBody] CrearMejoraDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (success, message, id) =
                    await _mejoraService.CrearAsync(dto);

                if (!success)
                    return BadRequest(new
                    {
                        mensaje = message
                    });

                _logger.LogInformation("Mejora creada correctamente.");

                return CreatedAtAction(nameof(Get),
                    new { id },
                    new
                    {
                        mensaje = "Mejora creada correctamente.",
                        id
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando mejora.");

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
            [FromBody] ActualizarMejoraDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existe =
                    await _mejoraService.ObtenerPorIdAsync<RespuestaMejoraDto>(id);

                if (existe == null)
                    return NotFound(new
                    {
                        mensaje = "La mejora solicitada no existe."
                    });

                var (success, message) =
                    await _mejoraService.ActualizarAsync(id, dto);

                if (!success)
                    return BadRequest(new
                    {
                        mensaje = message
                    });

                _logger.LogInformation("Mejora {Id} actualizada.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando mejora.");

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
                var existe =
                    await _mejoraService.ObtenerPorIdAsync<RespuestaMejoraDto>(id);

                if (existe == null)
                    return NotFound(new
                    {
                        mensaje = "La mejora solicitada no existe."
                    });

                var (success, message) =
                    await _mejoraService.EliminarAsync(id);

                if (!success)
                    return BadRequest(new
                    {
                        mensaje = message
                    });

                _logger.LogInformation("Mejora {Id} eliminada.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando mejora.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion
    }
}