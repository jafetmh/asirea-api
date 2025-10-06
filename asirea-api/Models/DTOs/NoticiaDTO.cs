using System.ComponentModel.DataAnnotations;

namespace asirea_api.Models.DTOs
{
    public class NoticiaDTO: RequestBaseDTO
    {
        public IFormFile? DocumentoArchivo { get; set; }
    }
}
