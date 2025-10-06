namespace asirea_api.Models.DTOs
{
    public class FichaTecnicaDTO : RequestBaseDTO
    {
        public IFormFile? DocumentoArchivo { get; set; }
    }
}
