namespace asirea_api.IServices
{
    public interface IArchivoService
    {
        Task<string> GuardarImagenAsync(IFormFile archivo);
        Task<string> GuardarDocumentoAsync(IFormFile archivo);
        Task<string?> ActualizarImagenAsync(IFormFile? nuevoArchivo, string? rutaAnterior);
        Task<string?> ActualizarDocumentoAsync(IFormFile? nuevoArchivo, string? rutaAnterior);
        void EliminarArchivo(string? ruta);
        bool ArchivoExiste(string? ruta);
        string? ObtenerUrlCompleta(string? rutaRelativa);
    }
}
