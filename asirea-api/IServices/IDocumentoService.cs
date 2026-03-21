using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IServices
{
    public interface IDocumentoService
    {
        Task<Response<IEnumerable<DocumentoDTO>>> ObtenerPorPublicacionAsync(int publicacionId);
        Task<Response<DocumentoDTO>> AgregarAsync(int publicacionId, IFormFile archivo);
        Task<Response<bool>> EliminarAsync(int id);
    }
}
