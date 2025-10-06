namespace asirea_api.Models.DTOs
{
    public abstract class ResponseBaseDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
