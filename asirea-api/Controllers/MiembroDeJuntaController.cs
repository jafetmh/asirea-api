using asirea_api.IRepository;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Mvc;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MiembroDeJuntaController : ControllerBase
    {
        private readonly IMiembroDeJuntaRepository _miembroDeJuntaRepository;

        public MiembroDeJuntaController(IMiembroDeJuntaRepository miembroDeJuntaRepository)
        {
            _miembroDeJuntaRepository = miembroDeJuntaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetMiembrosDeJuntaActivos()
        {
            Response<IEnumerable<MiembroDeJunta>> response = await _miembroDeJuntaRepository.GetMiembrosDeJuntaActivos();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("inactivos")]
        public async Task<IActionResult> GetMiembrosDeJuntaInactivos()
        {
            Response<IEnumerable<MiembroDeJunta>> response = await _miembroDeJuntaRepository.GetMiembrosDeJuntaInactivos();
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMiembroDeJuntaById(int id)
        {
            Response<MiembroDeJunta> response = await _miembroDeJuntaRepository.GetMiembroDeJuntaById(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMiembroDeJunta([FromForm] MiembroDeJuntaRequestDTO miembroRequestDTO)
        {
            Response<MiembroDeJunta> response = await _miembroDeJuntaRepository.CreateMiembroDeJunta(miembroRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMiembroDeJunta(int id, [FromForm] MiembroDeJuntaRequestDTO miembroRequestDTO)
        {
            Response<MiembroDeJunta> response = await _miembroDeJuntaRepository.UpdateMiembroDeJunta(id, miembroRequestDTO);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMiembroDeJunta(int id)
        {
            Response<bool> response = await _miembroDeJuntaRepository.DeleteMiembroDeJunta(id);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }
    }
}
