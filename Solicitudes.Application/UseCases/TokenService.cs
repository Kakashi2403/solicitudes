using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Application.UseCases
{
    /// <summary>
    /// Servicio de aplicación responsable de autenticar credenciales y emitir un JWT.
    /// </summary>
    /// <remarks>
    /// Flujo principal:
    /// 1) Valida credenciales contra el repositorio de autenticación (<see cref="IAuthRepositoryAdapter"/>).
    /// 2) Obtiene el rol del usuario y sus privilegios asociados.
    /// 3) Genera un token JWT firmando con la clave configurada en <see cref="JwtSettings"/>.
    /// 4) Devuelve el token en un <see cref="Response{T}"/> estándar del proyecto.
    ///
    /// Observaciones:
    /// - El token se construye con claims estándar (NameIdentifier, Name, Email, Role) y claims custom ("privilege").
    /// - El tiempo de expiración actualmente está fijo en 1 día; existe un setting (<see cref="JwtSettings.ExpirationMinutes"/>)
    ///   que podría usarse si se decide cambiar la política de expiración.
    /// </remarks>
    public class TokenService : ITokenService
    {
        private readonly IAuthRepositoryAdapter authRepo;
        private readonly ILogger<TokenResponse> logger;
        private readonly JwtSettings _jwtSettings;

        public TokenService(IAuthRepositoryAdapter authRepo, ILogger<TokenResponse> logger, IOptions<JwtSettings> jwtOptions)
        {
            this.authRepo = authRepo;
            this.logger = logger;
            _jwtSettings = jwtOptions?.Value ?? throw new ArgumentNullException(nameof(jwtOptions));

            if (string.IsNullOrWhiteSpace(_jwtSettings.SecretKey))
                throw new InvalidOperationException("JwtSettings.SecretKey no está configurada.");
        }

        /// <summary>
        /// Autentica las credenciales recibidas y retorna un Access Token JWT.
        /// </summary>
        /// <param name="credentials">Credenciales (Email/Password) enviadas por el cliente.</param>
        /// <returns>
        /// <see cref="Response{T}"/> con <see cref="TokenResponse"/> que incluye el JWT, o un error estandarizado.
        /// </returns>
        /// <exception cref="Exception">
        /// Lanza excepción controlada internamente cuando las credenciales son inválidas o el usuario está inactivo.
        /// El método captura la excepción y la convierte a <see cref="GenericError{T}"/>.
        /// </exception>
        public async Task<Response<TokenResponse>> GetToken(Credentials credentials)
        {
            try
            {
                var user = await authRepo.GetByCredentialsAsync(credentials.Email, credentials.Password)
                    ?? throw new Exception("Credenciales inválidas o usuario inactivo.");

                var token = new TokenResponse
                {
                    AccessToken = GenerateToken(user)
                };

                return new Response<TokenResponse> { Body = token };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al generar token");
                return GenericError<TokenResponse>.ExceptionMessage(ex.Message);
            }
        }

        /// <summary>
        /// Genera un JWT a partir de un usuario, su rol y sus privilegios.
        /// </summary>
        /// <param name="user">Usuario autenticado.</param>
        /// <returns>Token JWT serializado (string) listo para entregar al cliente.</returns>
        /// <remarks>
        /// Claims incluidos:
        /// - <see cref="ClaimTypes.NameIdentifier"/>: Id del usuario.
        /// - <see cref="ClaimTypes.Name"/>: Nombre completo.
        /// - <see cref="ClaimTypes.Email"/>: Email.
        /// - <see cref="ClaimTypes.Role"/>: Nombre del rol.
        /// - "privilege": un claim por cada privilegio (útil para autorización en frontend/back).
        ///
        /// Firma:
        /// - HMAC SHA-256 con clave simétrica (<see cref="JwtSettings.SecretKey"/>).
        ///
        /// Expiración:
        /// - Actualmente fija a 1 día desde UTC (DateTime.UtcNow.AddDays(1)).
        ///   Existe la alternativa comentada para usar minutos configurables.
        /// </remarks>
        private string GenerateToken(UsuarioCore user)
        {
            if (string.IsNullOrWhiteSpace(_jwtSettings.SecretKey))
                throw new InvalidOperationException("JwtSettings.SecretKey no está configurada.");

            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Convert.ToString(user.Id) ?? ""),
                new Claim(ClaimTypes.Name, user.Nombre ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };

            var handler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = handler.CreateToken(descriptor);
            return handler.WriteToken(token);
        }
    }
}
