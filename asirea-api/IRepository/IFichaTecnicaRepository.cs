using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using asirea_api.Models;

namespace asirea_api.IRepository
{
    public interface IFichaTecnicaRepository
    {
        Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllFichasTecnicas();
        Task<Response<PublicacionResponseDTO>> GetFichaTecnicaById(int id);
        Task<Response<PublicacionResponseDTO>> CreateFichaTecnica(PublicacionRequestDTO fichaTecnica);
        Task<Response<PublicacionResponseDTO>> UpdateFichaTecnica(int id, PublicacionRequestDTO fichaTecnica);
        Task<Response<bool>> DeleteFichaTecnica(int id);
    }
}
