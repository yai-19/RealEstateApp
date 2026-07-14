using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Dtos.Cuenta;
using RealEstateApp.Core.Application.Interfaces;

namespace RealEstateApi.Controllers.v1
{
    [ApiVersion("1.0")]
    public class AccountController : BaseApiController
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IAccountService accountService,
            ILogger<AccountController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        #region Login

        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] SolicitudLoginDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _logger.LogInformation("Intento de login para {Usuario}", request.Usuario);

                var result = await _accountService.LoginAsync(request);

                if (result == null)
                    return Unauthorized(new
                    {
                        mensaje = "Usuario o contraseña incorrectos."
                    });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al iniciar sesión.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion

        #region Registrar Desarrollador

        [HttpPost("registrar-desarrollador")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegistrarDesarrollador(
            [FromBody] SolicitudRegistroDevelopadorDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _logger.LogInformation("Registrando desarrollador {Usuario}", request.Usuario);

                var (success, message) =
                    await _accountService.RegistrarDevelopadorAsync(request);

                if (!success)
                    return BadRequest(new
                    {
                        mensaje = message
                    });

                return Created(string.Empty, new
                {
                    mensaje = "Desarrollador registrado correctamente."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar desarrollador.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        mensaje = "Error interno del servidor."
                    });
            }
        }

        #endregion

        #region Registrar Administrador

        [HttpPost("registrar-admin")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegistrarAdmin(
            [FromBody] SolicitudRegistroAdminDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _logger.LogInformation("Registrando administrador {Usuario}", request.Usuario);

                var (success, message) =
                    await _accountService.RegistrarAdminAsync(request);

                if (!success)
                    return BadRequest(new
                    {
                        mensaje = message
                    });

                return Created(string.Empty, new
                {
                    mensaje = "Administrador registrado correctamente."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar administrador.");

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