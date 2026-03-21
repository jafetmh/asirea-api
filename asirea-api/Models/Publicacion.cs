using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Models
{
    public class Publicacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? ImagenUrl { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public bool? Importante { get; set; }

        //Categoria FK
        public int CategoriaId { get; set; }
        public CategoriaPublicacion Categoria { get; set; }

        //Documentos de la publicación
        public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
        public DateTime FechaCreacion { get; set; }
    }
}
