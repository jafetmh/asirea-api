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
    public class FichaTecnicaController : ControllerBase
    {
        private readonly IFichaTecnicaRepository _fichaTecnicaRepository;
        private readonly NotificationService _notificationService;

        public FichaTecnicaController(IFichaTecnicaRepository fichaTecnicaRepository, NotificationService notificationService)
        {
            _fichaTecnicaRepository = fichaTecnicaRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFichasTecnicas()
        {
            Response<IEnumerable<PublicacionResponseDTO>> response = await _fichaTecnicaRepository.GetAllFichasTecnicas();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFichaTecnicaById(int id)
        {
            Response<PublicacionResponseDTO> response = await _fichaTecnicaRepository.GetFichaTecnicaById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFichaTecnica([FromForm] PublicacionRequestDTO requestDTO)
        {

            Response<PublicacionResponseDTO> response = await _fichaTecnicaRepository.CreateFichaTecnica(requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creada", response.Data);
            return Ok(new { message = "Ficha técnica creada y notificada." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFichaTecnica(int id, [FromForm] PublicacionRequestDTO requestDTO)
        {
            Response<PublicacionResponseDTO> response = await _fichaTecnicaRepository.UpdateFichaTecnica(id, requestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizada", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFichaTecnica(int id)
        {
            Response<bool> response = await _fichaTecnicaRepository.DeleteFichaTecnica(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminada", new Fichatecnica { Id = id });
            return Ok(response);
        }
    }
}
