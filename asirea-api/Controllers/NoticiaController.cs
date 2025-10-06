using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticiaController : ControllerBase
    {
        private readonly INoticiaRepository _noticiaRepository;

        public NoticiaController(INoticiaRepository noticiaRepository)
        {
            _noticiaRepository = noticiaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNoticias()
        {
            Response<IEnumerable<NoticiaResponseDTO>> response = await _noticiaRepository.GetAllNoticias();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoticiaById(int id)
        {
            Response<NoticiaResponseDTO> response = await _noticiaRepository.GetNoticiaById(id);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNoticia([FromForm] NoticiaDTO noticiaDto)
        {
            Response<Noticia> response = await _noticiaRepository.CreateNoticia(noticiaDto);
            if (!response.Success) return StatusCode(500, response);
            return CreatedAtAction(nameof(GetNoticiaById), new { id = response.Data.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNoticia(int id, [FromForm] NoticiaDTO noticiaDto)
        {
            Response<Noticia> response = await _noticiaRepository.UpdateNoticia(id, noticiaDto);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNoticia(int id)
        {
            Response<bool> response = await _noticiaRepository.DeleteNoticia(id);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }
    }
}
