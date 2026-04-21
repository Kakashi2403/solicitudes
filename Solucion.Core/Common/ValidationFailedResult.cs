using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Common
{
    /// <summary>
    /// Utilidad estática para construir respuestas estandarizadas
    /// cuando el modelo recibido en una petición HTTP es inválido.
    /// </summary>
    /// <remarks>
    /// Esta clase centraliza la transformación de los errores contenidos
    /// en <see cref="ModelStateDictionary"/> a la estructura de respuesta
    /// del dominio (<see cref="Response{T}"/>), permitiendo:
    /// <list type="bullet">
    /// <item>Unificar el formato de errores en toda la API.</item>
    /// <item>Evitar lógica repetida en los controladores.</item>
    /// <item>Facilitar el consumo de errores por parte del frontend.</item>
    /// </list>
    /// </remarks>
    public static class ValidationFailedResult
    {
        /// <summary>
        /// Construye un <see cref="BadRequestObjectResult"/> a partir de un
        /// <see cref="ModelStateDictionary"/> inválido.
        /// </summary>
        /// <param name="model">
        /// Estado del modelo proveniente del pipeline de validación de ASP.NET Core.
        /// Contiene todos los errores de validación detectados en la petición.
        /// </param>
        /// <returns>
        /// Un <see cref="BadRequestObjectResult"/> (HTTP 400) cuyo cuerpo es un
        /// <see cref="Response{T}"/> con la colección de errores mapeados a
        /// instancias de <see cref="Error"/>.
        /// </returns>
        /// <example>
        /// Uso típico en un controlador:
        /// <code>
        /// if (!ModelState.IsValid)
        ///     return ValidationFailedResult.ModelInvalidResult(ModelState);
        /// </code>
        /// </example>
        public static BadRequestObjectResult ModelInvalidResult(ModelStateDictionary model)
        {
            var response = new Response<string>()
            {
                Errors = model.Values.SelectMany(v => v.Errors)
                .Select(x =>
                new Error()
                {
                    Message = x.ErrorMessage
                })
            };
            return new BadRequestObjectResult(response);
        }
    }
}
