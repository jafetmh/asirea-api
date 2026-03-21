using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.IRepository
{
    public interface IPublicacionRepository
    {
        Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllAsync(PublicacionQueryParams queryParams);
        Task<Response<PublicacionResponseDTO?>> GetByIdAsync(int id);
        Task<Response<PublicacionResponseDTO>> CreateAsync(PublicacionRequestDTO dto);
        Task<Response<PublicacionResponseDTO>> UpdateAsync(int id, PublicacionRequestDTO dto);
        Task<Response<bool>> DeleteAsync(int id);
        Task<IEnumerable<CategoriaDto>> GetCategoriasActivasAsync();
    }
}
