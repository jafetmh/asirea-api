using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class PersonalRequestDTO
    {
        public int Id { get; set; }

        public IFormFile? ImagenArchivo { get; set; }
        public string Name { get; set; }
        [Required]
        public string Puesto { get; set; }
        public string? Profesion { get; set; }
    }
}
