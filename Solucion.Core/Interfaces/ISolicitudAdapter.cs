using System.Collections.Generic;
using System.Threading.Tasks;
using Solucion.Core.EntitiesCore;

namespace Solucion.Core.Interfaces
{
    public interface ISolicitudAdapter
    {
        Task<IEnumerable<SolicitudeCore>> ListAsync();
        Task<SolicitudeCore?> GetByIdAsync(int Id);
        Task<SolicitudeCore> CreateAsync(SolicitudeCore dto);
        Task<SolicitudeCore> UpdateAsync(SolicitudeCore solicitud);
        Task<SolicitudeCore> DeleteAsync(int Id);
        Task<IEnumerable<SolicitudeCore>> ListByUserIdAsync(int userId);
    }
}
