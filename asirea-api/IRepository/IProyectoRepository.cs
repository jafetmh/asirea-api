using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IProyectoRepository
    {
        Task<Response<IEnumerable<Proyecto>>> GetAllProyectos();
        Task<Response<Proyecto>> GetProyectoById(int id);
        Task<Response<Proyecto>> CreateProyecto(ProyectoDTO proyecto);
        Task<Response<Proyecto>> UpdateProyecto(int id, ProyectoDTO proyecto);
        Task<Response<bool>> DeleteProyecto(int id);
    }
}
