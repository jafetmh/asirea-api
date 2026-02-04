using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Models
{
    public abstract class ClaseBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Imagen { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        [Required]
        public string Categoria { get; set; } = string.Empty;
        public bool? Importante { get; set; }
        public string? Documento { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
