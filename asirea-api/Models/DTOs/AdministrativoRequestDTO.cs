using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class AdministrativoRequestDTO
    {
        public IFormFile? FotoArchivo { get; set; }

        [Required]
        public string Nombre { get; set; }
        public string? Ocupacion { get; set; }

        [Required]
        public string Puesto { get; set; }
    }
}
