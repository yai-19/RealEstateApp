using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.TipoVenta;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    [Authorize]
    public class TipoVentasController : BaseApiController
    {
        private readonly ITipoVentaService _tipoVentaService;
        private readonly ILogger<TipoVentasController> _logger;

        public TipoVentasController(
            ITipoVentaService tipoVentaService,
            ILogger<TipoVentasController> logger)
        {
            _tipoVentaService = tipoVentaService;
            _logger = logger;
        }

        #region Get All

        [HttpGet]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RespuestaTipoVentaDto>))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Obteniendo listado de tipos de venta.");

                var tipos = await _tipoVentaService.ObtenerTodosAsync<RespuestaTipoVentaDto>();

                if (tipos == null || !tipos.Any())
                    return NoContent();

                return Ok(tipos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tipos de venta.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion

        #region Get By Id

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Desarrollador")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RespuestaTipoVentaDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var tipo = await _tipoVentaService.ObtenerPorIdAsync<RespuestaTipoVentaDto>(id);

                if (tipo == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de venta solicitado no existe."
                    });
                }

                return Ok(tipo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo tipo de venta {Id}.", id);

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
        public async Task<IActionResult> Create([FromBody] CrearTipoVentaDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (success, message, id) = await _tipoVentaService.CrearAsync(dto);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de venta creado correctamente.");

                return CreatedAtAction(
                    nameof(GetById),
                    new { id },
                    new
                    {
                     mensaje = "Tipo de venta creado correctamente.",
                     id
                    });
                }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando tipo de venta.");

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
            [FromBody] ActualizarTipoVentaDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existe = await _tipoVentaService.ObtenerPorIdAsync<RespuestaTipoVentaDto>(id);

                if (existe == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de venta solicitado no existe."
                    });
                }

                var (success, message) = await _tipoVentaService.ActualizarAsync(id, dto);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de venta {Id} actualizado.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando tipo de venta.");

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
                var existe = await _tipoVentaService.ObtenerPorIdAsync<RespuestaTipoVentaDto>(id);

                if (existe == null)
                {
                    return NotFound(new
                    {
                        mensaje = "El tipo de venta solicitado no existe."
                    });
                }

                var (success, message) = await _tipoVentaService.EliminarAsync(id);

                if (!success)
                    return BadRequest(new { mensaje = message });

                _logger.LogInformation("Tipo de venta {Id} eliminado.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando tipo de venta.");

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error interno del servidor." });
            }
        }

        #endregion
    }
}