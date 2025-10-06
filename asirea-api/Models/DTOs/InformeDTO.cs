using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class InformeDTO: RequestBaseDTO
    {
        public IFormFile? DocumentoArchivo { get; set; }
    }
}
