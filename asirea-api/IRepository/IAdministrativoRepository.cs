using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IAdministrativoRepository
    {
        Task<Response<IEnumerable<Administrativo>>> GetAdministrativosActivos();
        Task<Response<IEnumerable<Administrativo>>> GetAdministrativosInactivos();
        Task<Response<Administrativo>> GetAdministrativoById(int id);
        Task<Response<Administrativo>> CreateAdministrativo(AdministrativoRequestDTO administrativo);
        Task<Response<Administrativo>> UpdateAdministrativo(int id, AdministrativoRequestDTO administrativo);
        Task<Response<bool>> DeleteAdministrativo(int id);
    }
}
