using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IInformeRepository
    {
        Task<Response<IEnumerable<Informe>>> GetAllInformes();
        Task<Response<Informe>> GetInformeById(int id);
        Task<Response<Informe>> CreateInforme(InformeDTO informe);
        Task<Response<Informe>> UpdateInforme(int id, InformeDTO informe);
        Task<Response<bool>> DeleteInforme(int id);
    }
}
