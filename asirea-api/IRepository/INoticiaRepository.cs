using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface INoticiaRepository
    {
        Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllNoticias();
        Task<Response<PublicacionResponseDTO>> GetNoticiaById(int id);
        Task<Response<Noticia>> CreateNoticia(PublicacionRequestDTO noticia);
        Task<Response<Noticia>> UpdateNoticia(int id, PublicacionRequestDTO noticia);
        Task<Response<Noticia>> DeleteNoticia(int id);
    }
}
