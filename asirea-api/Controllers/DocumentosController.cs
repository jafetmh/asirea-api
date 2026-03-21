using asirea_api.General;
using asirea_api.IServices;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/publicaciones/{publicacionId:int}/documentos")]
    [ApiController]
    public class DocumentosController : ControllerBase
    {
        private readonly IDocumentoService _documentoService;

        public DocumentosController(IDocumentoService documentoService)
        {
            _documentoService = documentoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPorPublicacion(int publicacionId)
        {
            try
            {
                Response<IEnumerable<DocumentoDTO>> response = await _documentoService.ObtenerPorPublicacionAsync(publicacionId);
                if (!response.Success) return NotFound(response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseResult.Result<IEnumerable<DocumentoDTO>>(false, ex.Message));
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Subir(int publicacionId, IFormFile archivo)
        {
            try
            {
                Response<DocumentoDTO> response = await _documentoService.AgregarAsync(publicacionId, archivo);
                if (!response.Success) return BadRequest(response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseResult.Result<DocumentoDTO>(false, ex.Message));
            }
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int publicacionId, int id)
        {
            try
            {
                Response<bool> response = await _documentoService.EliminarAsync(id);
                if (!response.Success) return NotFound(response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseResult.Result(false, ex.Message, false));
            }
        }
    }
}
