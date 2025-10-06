using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using asirea_api.Models;

namespace asirea_api.IRepository
{
    public interface IFichaTecnicaRepository
    {
        Task<Response<IEnumerable<Fichatecnica>>> GetAllFichasTecnicas();
        Task<Response<Fichatecnica>> GetFichaTecnicaById(int id);
        Task<Response<Fichatecnica>> CreateFichaTecnica(FichaTecnicaDTO fichaTecnica);
        Task<Response<Fichatecnica>> UpdateFichaTecnica(int id, FichaTecnicaDTO fichaTecnica);
        Task<Response<bool>> DeleteFichaTecnica(int id);
    }
}
