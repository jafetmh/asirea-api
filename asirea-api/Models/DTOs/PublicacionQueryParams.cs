namespace asirea_api.Models.DTOs
{
    public class PublicacionQueryParams
    {
        public int Pagina { get; set; } = 1; //para paginación
        public int TamañoPagina { get; set; } = 10; //para paginación
        public int? CategoriaId { get; set; }
        public string? CategoriaSlug { get; set; }
        public string? Busqueda { get; set; }
    }
}
