using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IColaboradorRepository
    {
        Task<Response<IEnumerable<Colaborador>>> GetAllColaboradores();
        Task<Response<Colaborador>> GetColaboradorById(int id);
        Task<Response<Colaborador>> CreateColaborador(PublicacionRequestDTO colaborador);
        Task<Response<Colaborador>> UpdateColaborador(int id, PublicacionRequestDTO colaborador);
        Task<Response<bool>> DeleteColaborador(int id);
    }
}
