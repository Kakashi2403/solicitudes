using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Solucion.Core.Common;
using Solucion.Core.EntitiesCore;
using Solucion.Core.Interfaces;

namespace Solicitudes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonajesController(ICharactersService charactersService) : ManageResponseController
    {

        private readonly ICharactersService _perService = charactersService;


        [HttpGet("ListCharacters")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PagedList<PersonajeCore>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PagedList<PersonajeCore>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PagedList<PersonajeCore>>>> ListCharacters([FromQuery] int? pageNumber, [FromQuery] int? pageSize) => Evaluate(await _perService.List(pageNumber, pageSize));


        [HttpGet("ListCharactersId")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PersonajeCore>>> ListUserId(int iduser) => Evaluate(await _perService.ListId(iduser));


        [HttpPost("CreateCharacters")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PersonajeCore>>> Create(PersonajeCore tblUserDTO)
        {
            return Evaluate(await _perService.Create(tblUserDTO));
        }


        [HttpPut("UpdateCharacters")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PersonajeCore>>> Update(PersonajeCore tblUser)
        {
            return Evaluate(await _perService.Update(tblUser));
        }


        [HttpDelete("DeleteCharacters")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PersonajeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PersonajeCore>>> Delete([FromQuery] int Id)
        {
            return Evaluate(await _perService.Delete(Id));
        }
    }
}
