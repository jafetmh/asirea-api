using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models
{
    public abstract class MiembroBase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Foto { get; set; }
        public string Nombre { get; set; }
        public string? Ocupacion { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaInactivo { get; set; }

        public bool Activo { get; set; } = true;
    }
}
