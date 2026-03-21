using asirea_api.Models;

namespace asirea_api.IRepository
{
    public interface IDocumentoRepository
    {
        Task<IEnumerable<Documento>> GetByPublicacionIdAsync(int publicacionId);
        Task<Documento?> GetByIdAsync(int id);
        Task<bool> PublicacionExisteAsync(int publicacionId);
        Task AddAsync(Documento documento);
        Task DeleteAsync(Documento documento);
    }
}
