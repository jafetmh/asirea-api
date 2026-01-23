using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IInformeRepository
    {
        Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllInformes();
        Task<Response<PublicacionResponseDTO>> GetInformeById(int id);
        Task<Response<Informe>> CreateInforme(PublicacionRequestDTO informe);
        Task<Response<Informe>> UpdateInforme(int id, PublicacionRequestDTO informe);
        Task<Response<bool>> DeleteInforme(int id);
    }
}
