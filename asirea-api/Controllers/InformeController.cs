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
    public class InformeController : ControllerBase
    {
        private readonly IInformeRepository _informeRepository;
        private readonly NotificationService _notificationService;

        public InformeController(IInformeRepository informeRepository, NotificationService notificationService)
        {
            _informeRepository = informeRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInformes()
        {
            Response<IEnumerable<PublicacionResponseDTO>> response = await _informeRepository.GetAllInformes();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInformeById(int id)
        {
            Response<PublicacionResponseDTO> response = await _informeRepository.GetInformeById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInforme([FromForm] PublicacionRequestDTO requestDTO)
        {

            Response<Informe> response = await _informeRepository.CreateInforme(requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creado", response.Data);
            return Ok(new { message = "Informe creado y notificado." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInforme(int id, [FromForm] PublicacionRequestDTO requestDTO)
        {
            Response<Informe> response = await _informeRepository.UpdateInforme(id, requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizado", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInforme(int id)
        {
            Response<bool> response = await _informeRepository.DeleteInforme(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminado", new Informe { Id = id });
            return Ok(response);
        }
    }
}
