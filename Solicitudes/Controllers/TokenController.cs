using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System.Net;

namespace Solicitudes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ManageResponseController
    {
        /// <summary>
        /// Servicio encargado de la generación y validación de tokens.
        /// </summary>

        private readonly ITokenService _tokenService;


        /// <summary>
        /// Constructor del controlador.
        /// </summary>
        /// <param name="tokenService">
        /// Implementación de <see cref="ITokenService"/> inyectada por el contenedor de dependencias.
        /// </param>
        public TokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        /// <summary>
        /// Autentica un usuario y genera un token JWT.
        /// </summary>
        /// <param name="credentials">
        /// Credenciales de acceso (por ejemplo: usuario/email y contraseña).
        /// </param>
        /// <returns>
        /// Respuesta estandarizada que contiene un <see cref="TokenResponse"/> con el JWT y
        /// la información asociada a la sesión.
        /// </returns>
        /// <remarks>
        /// Flujo general:
        /// 1. El cliente envía las credenciales en el cuerpo de la solicitud.
        /// 2. El controlador delega la validación y generación del token al servicio.
        /// 3. El resultado se procesa mediante <c>Evaluate</c> para normalizar la respuesta HTTP.
        ///
        /// El servicio define:
        /// - Validación de credenciales.
        /// - Manejo de errores (credenciales inválidas, usuario inactivo, etc.).
        /// - Contenido exacto del <see cref="TokenResponse"/> (token, expiración, claims, etc.).
        /// </remarks>

        [HttpPost]
        [ProducesResponseType(typeof(Response<TokenResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<TokenResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<TokenResponse>>> GetToken(Credentials credentials)
        {
            // Se delega completamente la lógica al servicio de tokens
            // y se estandariza la salida mediante Evaluate.
            return Evaluate(await _tokenService.GetToken(credentials));
        }
    }
}
