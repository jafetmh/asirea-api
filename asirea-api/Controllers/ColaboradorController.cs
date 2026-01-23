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
    public class ColaboradorController : ControllerBase
    {
        private readonly IColaboradorRepository _colaboradorRepository;
        private readonly NotificationService _notificationService;

        public ColaboradorController(IColaboradorRepository colaboradorRepository, NotificationService notificationService)
        {
            _colaboradorRepository = colaboradorRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllColaboradores()
        {
            Response<IEnumerable<Colaborador>> response = await _colaboradorRepository.GetAllColaboradores();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetColaboradorById(int id)
        {
            Response<Colaborador> response = await _colaboradorRepository.GetColaboradorById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateColaborador([FromForm] PublicacionRequestDTO requestDTO)
        {

            Response<Colaborador> response = await _colaboradorRepository.CreateColaborador(requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creado", response.Data);
            return Ok(new { message = "Colaborador creado y notificado." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateColaborador(int id, [FromForm] PublicacionRequestDTO requestDTO)
        {
            Response<Colaborador> response = await _colaboradorRepository.UpdateColaborador(id, requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizado", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteColaborador(int id)
        {
            Response<bool> response = await _colaboradorRepository.DeleteColaborador(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminado", new Colaborador { Id = id });
            return Ok(response);
        }
    }
}
