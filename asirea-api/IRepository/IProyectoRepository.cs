using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IProyectoRepository
    {
        Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllProyectos();
        Task<Response<PublicacionResponseDTO>> GetProyectoById(int id);
        Task<Response<Proyecto>> CreateProyecto(PublicacionRequestDTO proyecto);
        Task<Response<Proyecto>> UpdateProyecto(int id, PublicacionRequestDTO proyecto);
        Task<Response<bool>> DeleteProyecto(int id);
    }
}
