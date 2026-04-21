using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Interfaces
{
    public interface ISolicitudService
    {
        Task<Response<PagedList<SolicitudeCore>>> List(int? pageNumber = null, int? pageSize = null);
        Task<Response<SolicitudeCore>> ListId(int Id);
        Task<Response<SolicitudeCore>> Create(SolicitudeCore solicitudeCore);
        Task<Response<SolicitudeCore>> Update(SolicitudeCore solicitudeCore);
        Task<Response<SolicitudeCore>> Delete(int Id);
    }
}
