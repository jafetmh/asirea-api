using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface INoticiaRepository
    {
        Task<Response<IEnumerable<NoticiaResponseDTO>>> GetAllNoticias();
        Task<Response<NoticiaResponseDTO>> GetNoticiaById(int id);
        Task<Response<Noticia>> CreateNoticia(NoticiaDTO noticia);
        Task<Response<Noticia>> UpdateNoticia(int id, NoticiaDTO noticia);
        Task<Response<bool>> DeleteNoticia(int id);
    }
}
