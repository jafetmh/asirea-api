namespace asirea_api.Models.DTOs
{
    public class PublicacionResponseDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool? Importante { get; set; }
        public string? ImagenPortadaUrl { get; set; }
        public CategoriaDto Categoria { get; set; }
        public IEnumerable<DocumentoDTO> Documentos { get; set; } = [];
        public DateTime FechaCreacion { get; set; }
    }
}
