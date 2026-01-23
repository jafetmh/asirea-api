using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using asirea_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProyectoController : ControllerBase
    {
        private readonly IProyectoRepository _proyectoRepository;
        private readonly NotificationService _notificationService;

        public ProyectoController(IProyectoRepository proyectoRepository, NotificationService notificationService)
        {
            _proyectoRepository = proyectoRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProyectos()
        {
            Response<IEnumerable<PublicacionResponseDTO>> response = await _proyectoRepository.GetAllProyectos();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProyectoById(int id)
        {
            Response<PublicacionResponseDTO> response = await _proyectoRepository.GetProyectoById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProyecto([FromForm] PublicacionRequestDTO requestDTO)
        {

            Response<Proyecto> response = await _proyectoRepository.CreateProyecto(requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creado", response.Data);
            return Ok(new { message = "Proyecto creado y notificado." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProyecto(int id, [FromForm] PublicacionRequestDTO requestDTO)
        {
            Response<Proyecto> response = await _proyectoRepository.UpdateProyecto(id, requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizado", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProyecto(int id)
        {
            Response<bool> response = await _proyectoRepository.DeleteProyecto(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminado", new Proyecto { Id = id });
            return Ok(response);
        }
    }
}
