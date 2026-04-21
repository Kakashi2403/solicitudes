using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Interfaces
{
    public interface ICharactersAdapter
    {
        Task<IEnumerable<PersonajeCore>> ListAsync();
        Task<PersonajeCore> GetByIdAsync(int Id);
        Task<PersonajeCore> CreateAsync(PersonajeCore user);
        Task<PersonajeCore> UpdateAsync(PersonajeCore user);
        Task<PersonajeCore> DeleteAsync(int Id);
    }
}
