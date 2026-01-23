using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministrativoController : ControllerBase
    {
        private readonly IAdministrativoRepository _administrativoRepository;

        public AdministrativoController(IAdministrativoRepository administrativoRepository)
        {
            _administrativoRepository = administrativoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAdministrativos()
        {
            Response<IEnumerable<Administrativo>> response = await _administrativoRepository.GetAllAdministrativos();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdministrativoById(int id)
        {
            Response<Administrativo> response = await _administrativoRepository.GetAdministrativoById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdministrativo([FromForm] AdministrativoRequestDTO administrativoRequestDTO)
        {
            Response<Administrativo> response = await _administrativoRepository.CreateAdministrativo(administrativoRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdministrativo(int id, [FromForm] AdministrativoRequestDTO administrativoRequestDTO)
        {
            Response<Administrativo> response = await _administrativoRepository.UpdateAdministrativo(id, administrativoRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdministrativo(int id)
        {
            Response<bool> response = await _administrativoRepository.DeleteAdministrativo(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }
    }
}
