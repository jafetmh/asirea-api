using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class RequestBaseDTO
    {
        [Required, MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required, MaxLength(2000)]
        public string Descripcion { get; set; } = string.Empty;

        public IFormFile? ImagenArchivo { get; set; }
    }
}
