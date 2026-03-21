using asirea_api.Hubs;
using asirea_api.IRepository;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace asirea_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicacionesController : ControllerBase
    {
        private readonly IPublicacionRepository _publicacionRepository;
        private readonly IHubContext<AppHub> _hubContext;

        public PublicacionesController(IPublicacionRepository publicacionRepository, IHubContext<AppHub> hubContext)
        {
            _publicacionRepository = publicacionRepository;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPublicaciones([FromQuery] PublicacionQueryParams queryParams)
        {
            Response<IEnumerable<PublicacionResponseDTO>> response = await _publicacionRepository.GetAllAsync(queryParams);
            if (!response.Success) return StatusCode(500, response);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPublicacionPorId(int id)
        {
            Response<PublicacionResponseDTO?> response = await _publicacionRepository.GetByIdAsync(id);
            if (!response.Success) return NotFound(response);
            return Ok(response);
        }

        [HttpGet("categorias")]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var categorias = await _publicacionRepository.GetCategoriasActivasAsync();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromForm] PublicacionRequestDTO dto)
        {
            Response<PublicacionResponseDTO> response = await _publicacionRepository.CreateAsync(dto);
            if (!response.Success) return StatusCode(500, response);
            await _hubContext.Clients.All.SendAsync("PublicacionCreada", response.Data);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromForm] PublicacionRequestDTO dto)
        {
            Response<PublicacionResponseDTO> response = await _publicacionRepository.UpdateAsync(id, dto);
            if (!response.Success) return StatusCode(500, response);
            await _hubContext.Clients.All.SendAsync("PublicacionActualizada", response.Data);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            Response<bool> response = await _publicacionRepository.DeleteAsync(id);
            if (!response.Success) return StatusCode(500, response);
            await _hubContext.Clients.All.SendAsync("PublicacionEliminada", new { Id = id });
            return Ok(response);
        }
    }
}
