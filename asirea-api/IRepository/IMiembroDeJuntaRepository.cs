using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IMiembroDeJuntaRepository
    {
        Task<Response<IEnumerable<MiembroDeJunta>>> GetMiembrosDeJuntaActivos();
        Task<Response<IEnumerable<MiembroDeJunta>>> GetMiembrosDeJuntaInactivos();
        Task<Response<MiembroDeJunta>> GetMiembroDeJuntaById(int id);
        Task<Response<MiembroDeJunta>> CreateMiembroDeJunta(MiembroDeJuntaRequestDTO miembroDeJunta);
        Task<Response<MiembroDeJunta>> UpdateMiembroDeJunta(int id, MiembroDeJuntaRequestDTO miembroDeJunta);
        Task<Response<bool>> DeleteMiembroDeJunta(int id);
    }
}
