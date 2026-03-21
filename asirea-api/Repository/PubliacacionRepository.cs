using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class PubliacacionRepository : IPublicacionRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IStorageService _storageService;

        public PubliacacionRepository(AsireaDbContext context, IStorageService storageService)
        {
            _context        = context;
            _storageService = storageService;
        }

        private static PublicacionResponseDTO MapToDto(Publicacion p) => new()
        {
            Id               = p.Id,
            Titulo           = p.Titulo,
            Descripcion      = p.Descripcion,
            Importante       = p.Importante,
            ImagenPortadaUrl = p.ImagenUrl,
            FechaCreacion    = p.FechaCreacion,
            Categoria        = new CategoriaDto
            {
                Id     = p.Categoria.Id,
                Nombre = p.Categoria.Nombre,
                Slug   = p.Categoria.Slug
            },
            Documentos = p.Documentos.Select(d => new DocumentoDTO
            {
                Id          = d.Id,
                Nombre      = d.Nombre,
                Url         = d.Url,
                FechaSubida = d.FechaSubida,
            })
        };

        public async Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllAsync(PublicacionQueryParams queryParams)
        {
            var query = _context.Publicaciones
                        .Include(p => p.Categoria)
                        .AsQueryable();

            if (queryParams.CategoriaId.HasValue)
                query = query.Where(p => p.CategoriaId == queryParams.CategoriaId.Value);

            if (!string.IsNullOrWhiteSpace(queryParams.CategoriaSlug))
                query = query.Where(p => p.Categoria.Slug == queryParams.CategoriaSlug);

            if (!string.IsNullOrWhiteSpace(queryParams.Busqueda))
                query = query.Where(p =>
                    p.Titulo.Contains(queryParams.Busqueda) ||
                    p.Descripcion.Contains(queryParams.Busqueda));

            var items = await query
                .OrderByDescending(p => p.FechaCreacion)
                .Skip((queryParams.Pagina - 1) * queryParams.TamañoPagina)
                .Take(queryParams.TamañoPagina)
                .ToListAsync();

            return ResponseResult.Result(true, "Publicaciones", items.Select(MapToDto));
        }

        public async Task<Response<PublicacionResponseDTO?>> GetByIdAsync(int id)
        {
            try
            {
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Categoria)
                    .Include(p => p.Documentos)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null)
                    return ResponseResult.Result<PublicacionResponseDTO?>(false, "Publicación no encontrada.");

                return ResponseResult.Result<PublicacionResponseDTO?>(true, default, MapToDto(publicacion));
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> CreateAsync(PublicacionRequestDTO dto)
        {
            try
            {
                var categoria = await _context.CategoriasPublicacion
                    .FirstOrDefaultAsync(c => c.Id == dto.CategoriaId);

                if (categoria == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Categoría no encontrada.");

                string? imagenUrl = null;
                if (dto.ImagenArchivo != null)
                    imagenUrl = await _storageService.GuardarImagenAsync(dto.ImagenArchivo);

                var publicacion = new Publicacion
                {
                    Titulo        = dto.Titulo,
                    Descripcion   = dto.Descripcion,
                    Importante    = dto.Importante,
                    CategoriaId   = categoria.Id,
                    Categoria     = categoria,
                    ImagenUrl     = imagenUrl,
                    FechaCreacion = DateTime.UtcNow
                };

                _context.Publicaciones.Add(publicacion);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Error al crear la publicación.");

                return ResponseResult.Result(true, default, MapToDto(publicacion));
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> UpdateAsync(int id, PublicacionRequestDTO dto)
        {
            try
            {
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Categoria)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Publicación no encontrada.");

                var categoria = await _context.CategoriasPublicacion
                    .FirstOrDefaultAsync(c => c.Id == dto.CategoriaId);

                if (categoria == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Categoría no encontrada.");

                publicacion.CategoriaId = categoria.Id;
                publicacion.Categoria   = categoria;
                publicacion.Titulo      = dto.Titulo;
                publicacion.Descripcion = dto.Descripcion;
                publicacion.Importante  = dto.Importante;
                publicacion.ImagenUrl   = await _storageService.ActualizarImagenAsync(dto.ImagenArchivo, publicacion.ImagenUrl);

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Error al actualizar la publicación.");

                return ResponseResult.Result(true, default, MapToDto(publicacion));
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteAsync(int id)
        {
            try
            {
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Documentos)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null)
                    return ResponseResult.Result(false, "Publicación no encontrada.", false);

                // Eliminar de Cloudinary: imagen de portada + todos los documentos asociados.
                var eliminaciones = new List<Task>
                {
                    _storageService.EliminarArchivoAsync(publicacion.ImagenUrl),
                };
                eliminaciones.AddRange(
                    publicacion.Documentos.Select(d => _storageService.EliminarArchivoAsync(d.Url))
                );
                await Task.WhenAll(eliminaciones);

                _context.Publicaciones.Remove(publicacion);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result(false, "Error al eliminar la publicación.", false);

                return ResponseResult.Result(true, "Publicación eliminada satisfactoriamente.", true);
            }
            catch { throw; }
        }

        public async Task<IEnumerable<CategoriaDto>> GetCategoriasActivasAsync()
        {
            return await _context.CategoriasPublicacion
                .Where(c => c.Activa)
                .OrderBy(c => c.Orden)
                .Select(c => new CategoriaDto { Id = c.Id, Nombre = c.Nombre, Slug = c.Slug })
                .ToListAsync();
        }
    }
}
