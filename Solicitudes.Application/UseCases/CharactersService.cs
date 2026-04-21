using Microsoft.Extensions.Logging;
using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Application.UseCases
{
    public class CharactersService(ICharactersAdapter charactersAdapter, ILogger<CharactersService> logger) :ICharactersService
    {
        public async Task<Response<PagedList<PersonajeCore>>> List(int? pageNumber = null, int? pageSize = null)
        {
            try
            {
                int currentPage = pageNumber ?? 1;
                int currentSize = pageSize ?? 10;

                var usuarios = await charactersAdapter.ListAsync();

                var totalItems = usuarios.Count();
                var totalPages = (int)Math.Ceiling(totalItems / (double)currentSize);

                var pagedUsuarios = usuarios
                    .Skip((currentPage - 1) * currentSize)
                    .Take(currentSize)
                    .ToList();

                var pagedList = new PagedList<PersonajeCore>
                {
                    PageNumber = currentPage,
                    PageSize = currentSize,
                    TotalPages = totalPages,
                    List = pagedUsuarios
                };

                return new Response<PagedList<PersonajeCore>> { Body = pagedList };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al obtener la lista de personajes");
                return GenericError<PagedList<PersonajeCore>>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<PersonajeCore>> ListId(int Id)
        {
            try
            {
                var user = await charactersAdapter.GetByIdAsync(Id);
                return new Response<PersonajeCore> { Body = user };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al obtener personaje por ID");
                return GenericError<PersonajeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<PersonajeCore>> Create(PersonajeCore dto)
        {
            try
            {

                    var mapped = await charactersAdapter.CreateAsync(dto);
                    return new Response<PersonajeCore> { Body = mapped };

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al crear personaje");
                return GenericError<PersonajeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<PersonajeCore>> Update(PersonajeCore dto)
        {
            try
            {
                var mapped = await charactersAdapter.UpdateAsync(dto);
                return new Response<PersonajeCore> { Body = mapped };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al actualizar personaje");
                return GenericError<PersonajeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<PersonajeCore>> Delete(int Id)
        {
            try
            {
                var user = await charactersAdapter.DeleteAsync(Id);
                return new Response<PersonajeCore> { Body = user };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al eliminar personaje");
                return GenericError<PersonajeCore>.ExceptionMessage(ex.Message);
            }
        }
    }
}
