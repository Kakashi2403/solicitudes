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
    public class SolicitudService(ISolicitudAdapter solicitudAdapter, ILogger<SolicitudService> logger) : ISolicitudService
    {
        public async Task<Response<PagedList<SolicitudeCore>>> List(int? pageNumber = null, int? pageSize = null)
        {
            try
            {
                int currentPage = pageNumber ?? 1;
                int currentSize = pageSize ?? 10;

                var usuarios = await solicitudAdapter.ListAsync();

                var totalItems = usuarios.Count();
                var totalPages = (int)Math.Ceiling(totalItems / (double)currentSize);

                var pagedUsuarios = usuarios
                    .Skip((currentPage - 1) * currentSize)
                    .Take(currentSize)
                    .ToList();

                var pagedList = new PagedList<SolicitudeCore>
                {
                    PageNumber = currentPage,
                    PageSize = currentSize,
                    TotalPages = totalPages,
                    List = (IEnumerable<SolicitudeCore>)pagedUsuarios
                };

                return new Response<PagedList<SolicitudeCore>> { Body = pagedList };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al obtener la lista de solicitudes");
                return GenericError<PagedList<SolicitudeCore>>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<SolicitudeCore>> ListId(int Id)
        {
            try
            {
                var user = await solicitudAdapter.GetByIdAsync(Id);
                return new Response<SolicitudeCore> { Body = user };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al obtener solicitud por ID");
                return GenericError<SolicitudeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<SolicitudeCore>> Create(SolicitudeCore dto)
        {
            try
            {

                var mapped = await solicitudAdapter.CreateAsync(dto);
                return new Response<SolicitudeCore> { Body = mapped };

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al crear solicitud");
                return GenericError<SolicitudeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<SolicitudeCore>> Update(SolicitudeCore dto)
        {
            try
            {
                var mapped = await solicitudAdapter.UpdateAsync(dto);
                return new Response<SolicitudeCore> { Body = mapped };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al actualizar solicitud");
                return GenericError<SolicitudeCore>.ExceptionMessage(ex.Message);
            }
        }

        public async Task<Response<SolicitudeCore>> Delete(int Id)
        {
            try
            {
                var user = await solicitudAdapter.DeleteAsync(Id);
                return new Response<SolicitudeCore> { Body = user };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al eliminar solicitud");
                return GenericError<SolicitudeCore>.ExceptionMessage(ex.Message);
            }
        }
    }
}
