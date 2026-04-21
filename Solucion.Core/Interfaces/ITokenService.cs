using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion.Core.Interfaces
{
    public interface ITokenService
    {
        Task<Response<TokenResponse>> GetToken(Credentials credentials);
    }
}
