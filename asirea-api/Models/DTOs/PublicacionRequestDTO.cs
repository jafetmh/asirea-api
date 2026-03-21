using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class PublicacionRequestDTO
    {
        [Required, MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required, MaxLength(2000)]
        public string Descripcion { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public bool Importante { get; set; } = false;
        public IFormFile? ImagenArchivo { get; set; }
    }
}
