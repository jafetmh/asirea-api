namespace asirea_api.Models
{
    public class Documento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Url { get; set; }
        public string TipoMime { get; set; }
        public long TamanoBytes { get; set; }
        public DateTime FechaSubida { get; set; }

        //Relación
        public int PublicacionId { get; set; }
        public Publicacion Publicacion { get; set; }

    }
}
