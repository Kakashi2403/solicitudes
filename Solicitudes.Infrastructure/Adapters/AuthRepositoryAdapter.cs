using AutoMapper;
using Solicitudes.Infrastructure.Persistencia.Entidades;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Infrastructure.Adapters
{
    /// Adaptador de repositorio para autenticación y autorización (AuthN/AuthZ).
    /// </summary>
    /// <remarks>
    /// Responsabilidades principales:
    /// - Autenticar un usuario por credenciales (email + password) contra la fuente de datos.
    ///
    /// Consideraciones:
    /// - Este adaptador trabaja sobre el patrón <see cref="IUnitOfWork"/> + repositorios genéricos.
    /// - Mapea entidades persistentes (scaffold / EF) a modelos Core (DTOs) usando <see cref="IMapper"/>.
    /// - La validación/seguridad de credenciales (hashing, salting, timing attacks, etc.) no se
    ///   implementa aquí; este repositorio únicamente consulta el almacenamiento según los valores recibidos.
    /// </remarks>
    public class AuthRepositoryAdapter : IAuthRepositoryAdapter
    {
        /// <summary>
        /// Unidad de trabajo para acceso a repositorios genéricos y transacciones de persistencia.
        /// </summary>
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Mapeador de entidades de persistencia a modelos de dominio Core.
        /// </summary>
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor con inyección de dependencias.
        /// </summary>
        /// <param name="unitOfWork">Unidad de trabajo para operar repositorios.</param>
        /// <param name="mapper">AutoMapper para convertir entidades persistentes a modelos Core.</param>
        public AuthRepositoryAdapter(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtiene un usuario por credenciales (email y password) siempre que esté activo.
        /// </summary>
        /// <param name="email">Email del usuario (se recorta con <c>Trim()</c>).</param>
        /// <param name="password">Contraseña (se recorta con <c>Trim()</c>).</param>
        /// <returns>
        /// Un <see cref="UsuarioCore"/> si existe coincidencia exacta (email + password + activo),
        /// de lo contrario <c>null</c>.
        /// </returns>
        /// <remarks>
        /// Flujo:
        /// 1) Normaliza entradas (Trim) para evitar fallos por espacios.
        /// 2) Consulta la tabla <see cref="users"/>:
        ///    - email == trimmedEmail
        ///    - password_digest == trimmedPassword
        ///    - asset == 1 (activo)
        /// 3) Si se encuentra el usuario:
        ///    - Consulta casas asociadas en <see cref="user_casa_empennos"/> por <c>user_id</c>.
        ///    - Asigna la navegación <c>user.user_casa_empennos</c> para retornar el modelo completo.
        /// 4) Mapea a <see cref="UsuarioCore"/>.
        ///
        /// Nota importante:
        /// - Esta implementación asume que <c>password_digest</c> contiene el valor comparable directamente.
        /// - El uso de <c>user!</c> implica una suposición de no-null tras la consulta; en caso de no existir
        ///   usuario, este método retornará null, pero la consulta de casas podría lanzar NullReference si
        ///   se evalúa con user nulo.
        /// </remarks>
        public async Task<UsuarioCore?> GetByCredentialsAsync(string email, string password)
        {
            var trimmedEmail = email.Trim();
            var trimmedPassword = password.Trim();

            var user = (await _unitOfWork.Repository<Usuario>().GetAsync(x =>
                x.Email == trimmedEmail &&
                x.PasswordHash == trimmedPassword &&
                x.Activo == true)).FirstOrDefault();

            return user is not null ? _mapper.Map<UsuarioCore>(user) : null;
        }
    }
}
