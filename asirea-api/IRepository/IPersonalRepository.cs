using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IPersonalRepository
    {
        Task<Response<IEnumerable<Personal>>> GetAllPersonal();
        Task<Response<Personal>> GetPersonalById(int id);
        Task<Response<Personal>> CreatePersonal(PersonalRequestDTO personal);
        Task<Response<Personal>> UpdatePersonal(int id, PersonalRequestDTO personal);
        Task<Response<bool>> DeletePersonal(int id);
    }
}
