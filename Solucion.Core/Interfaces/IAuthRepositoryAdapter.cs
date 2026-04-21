using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Interfaces
{
    public interface IAuthRepositoryAdapter
    {
        Task<UsuarioCore?> GetByCredentialsAsync(string email, string password);
    }
}
