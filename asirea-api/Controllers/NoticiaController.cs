using asirea_api.Hubs;
using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using asirea_api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticiaController : ControllerBase
    {
        private readonly INoticiaRepository _noticiaRepository;
        private readonly NotificationService _notificationService;

        public NoticiaController(INoticiaRepository noticiaRepository, NotificationService notificationService)
        {
            _noticiaRepository = noticiaRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNoticias()
        {
            Response<IEnumerable<PublicacionResponseDTO>> response = await _noticiaRepository.GetAllNoticias();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNoticiaById(int id)
        {
            Response<PublicacionResponseDTO> response = await _noticiaRepository.GetNoticiaById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNoticia([FromForm] PublicacionRequestDTO noticiaDto)
        {

            Response<Noticia> response = await _noticiaRepository.CreateNoticia(noticiaDto);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creada", response.Data);
            return Ok(new { message = "Noticia creada y notificada." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNoticia(int id, [FromForm] PublicacionRequestDTO noticiaDto)
        {
            Response<Noticia> response = await _noticiaRepository.UpdateNoticia(id, noticiaDto);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizada", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNoticia(int id)
        {
            Response<Noticia> response = await _noticiaRepository.DeleteNoticia(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminada", response.Data);
            return Ok(response);
        }
    }
}
