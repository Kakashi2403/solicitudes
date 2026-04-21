using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Solucion.Core.EntitiesCore;

namespace Solicitudes.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registra y valida la sección JwtSettings en la configuración.
        /// Faill‑fast en arranque si falta la clave; permite override desde:
        /// - user-secrets / appsettings / environment variables (recomendado)
        /// - variable de entorno específica: JWT_SECRET o JWT_EXPIRATION
        /// Esto permite trabajar en local con user-secrets y desplegar en Azure con App Settings.
        /// </summary>
        public static IServiceCollection AddJwtSettings(this IServiceCollection services, IConfiguration configuration)
        {
            var section = configuration.GetSection("JwtSettings");

            // Bind inicial desde la configuración (appsettings, user-secrets, env vars si están añadidos al Configuration)
            services.Configure<JwtSettings>(section);

            // Validación y fail-fast en arranque
            services.AddOptions<JwtSettings>()
                .Bind(section)
                .Validate(settings => !string.IsNullOrWhiteSpace(settings.SecretKey), "JwtSettings.SecretKey no está configurada.")
                .ValidateOnStart();

            // Permitir override explícito desde variables de entorno convenientes (útil en CI/CD / Azure)
            // Primero comprobamos si hay variables de entorno dedicadas; si existen, las aplicamos con PostConfigure.
            var envSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                            ?? Environment.GetEnvironmentVariable("JwtSettings__SecretKey")
                            ?? configuration["JwtSettings:SecretKey"];

            if (!string.IsNullOrWhiteSpace(envSecret))
            {
                services.PostConfigure<JwtSettings>(opts =>
                {
                    opts.SecretKey = envSecret;
                });
            }

            var envExpiration = Environment.GetEnvironmentVariable("JWT_EXPIRATION")
                                ?? Environment.GetEnvironmentVariable("JwtSettings__ExpirationMinutes")
                                ?? configuration["JwtSettings:ExpirationMinutes"];

            if (int.TryParse(envExpiration, out var minutes))
            {
                services.PostConfigure<JwtSettings>(opts => opts.ExpirationMinutes = minutes);
            }

            return services;
        }
    }
}