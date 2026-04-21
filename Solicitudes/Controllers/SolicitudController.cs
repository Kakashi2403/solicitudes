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
    public class SolicitudController(ISolicitudService solicitudService) : ManageResponseController
    {

        private readonly ISolicitudService _solService = solicitudService;


        [HttpGet("ListSolicitud")]
        [Authorize]
        [ProducesResponseType(typeof(Response<PagedList<SolicitudeCore>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<PagedList<SolicitudeCore>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<PagedList<SolicitudeCore>>>> ListCharacters([FromQuery] int? pageNumber, [FromQuery] int? pageSize) => Evaluate(await _solService.List(pageNumber, pageSize));


        [HttpGet("ListSolicitudId")]
        [Authorize]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<SolicitudeCore>>> ListUserId(int Id) => Evaluate(await _solService.ListId(Id));

        [HttpPost("CreateSolicitud")]
        [Authorize]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<SolicitudeCore>>> Create(SolicitudeCore dto)
        {
            return Evaluate(await _solService.Create(dto));
        }


        [HttpPut("UpdateSolicitud")]
        [Authorize]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<SolicitudeCore>>> Update(SolicitudeCore dto)
        {
            return Evaluate(await _solService.Update(dto));
        }


        [HttpDelete("DeleteSolicitud")]
        [Authorize]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<SolicitudeCore>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<SolicitudeCore>>> Delete([FromQuery] int Id)
        {
            return Evaluate(await _solService.Delete(Id));
        }
    }
}
