using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models
{
    public class Personal
    {
        public int Id { get; set; }

        public string? Imagen { get; set; }
        public string Name { get; set; }
        [Required]
        public string Puesto { get; set; }
        public string? Profesion {  get; set; }
    }

}
