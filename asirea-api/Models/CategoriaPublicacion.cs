namespace asirea_api.Models
{
    public class CategoriaPublicacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Slug {  get; set; }
        public string? Descripcion { get; set; }
        public bool Activa { get; set; }
        public int Orden {  get; set; }

        public ICollection<Publicacion> Publicaciones { get; set; }
    }
}
