using asirea_api.IRepository;
using asirea_api.Models;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class DocumentoRepository : IDocumentoRepository
    {
        private readonly AsireaDbContext _context;

        public DocumentoRepository(AsireaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Documento>> GetByPublicacionIdAsync(int publicacionId)
        {
            return await _context.Documentos
                .Where(d => d.PublicacionId == publicacionId)
                .OrderBy(d => d.FechaSubida)
                .ToListAsync();
        }

        public async Task<Documento?> GetByIdAsync(int id)
        {
            return await _context.Documentos.FindAsync(id);
        }

        public async Task<bool> PublicacionExisteAsync(int publicacionId)
        {
            return await _context.Publicaciones.AnyAsync(p => p.Id == publicacionId);
        }

        public async Task AddAsync(Documento documento)
        {
            _context.Documentos.Add(documento);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Documento documento)
        {
            _context.Documentos.Remove(documento);
            await _context.SaveChangesAsync();
        }
    }
}
