namespace asirea_api.IServices
{
    public interface IStorageService
    {
        Task<string> GuardarImagenAsync(IFormFile archivo);
        Task<string> GuardarDocumentoAsync(IFormFile archivo);
        Task<string?> ActualizarImagenAsync(IFormFile? nuevoArchivo, string? urlAnterior);
        Task<string?> ActualizarDocumentoAsync(IFormFile? nuevoArchivo, string? urlAnterior);
        Task EliminarArchivoAsync(string? url);
    }
}
