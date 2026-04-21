using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Interfaces
{
    public interface ICharactersService
    {
        Task<Response<PagedList<PersonajeCore>>> List(int? pageNumber = null, int? pageSize = null);
        Task<Response<PersonajeCore>> ListId(int Id);
        Task<Response<PersonajeCore>> Create(PersonajeCore dto);
        Task<Response<PersonajeCore>> Update(PersonajeCore user);
        Task<Response<PersonajeCore>> Delete(int Id);
    }
}
