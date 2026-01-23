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
    public class PersonalController : ControllerBase
    {
        private readonly IPersonalRepository _personalRepository;
        private readonly NotificationService _notificationService;

        public PersonalController(IPersonalRepository personalRepository, NotificationService notificationService)
        {
            _personalRepository = personalRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPersonal()
        {
            Response<IEnumerable<Personal>> response = await _personalRepository.GetAllPersonal();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonalById(int id)
        {
            Response<Personal> response = await _personalRepository.GetPersonalById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePersonal([FromForm] PersonalRequestDTO personalRequestDTO)
        {
            Response<Personal> response = await _personalRepository.CreatePersonal(personalRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Creado", response.Data);
            return Ok(new { message = "Personal creado y notificado.", data = response.Data });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonal(int id, [FromForm] PersonalRequestDTO personalRequestDTO)
        {
            Response<Personal> response = await _personalRepository.UpdatePersonal(id, personalRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Actualizado", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonal(int id)
        {
            Response<bool> response = await _personalRepository.DeletePersonal(id);
            if (!response.Success) return StatusCode(500, response);
            await _notificationService.NotifyChange("Eliminado", new Personal { Id = id });
            return Ok(response);
        }
    }
}
