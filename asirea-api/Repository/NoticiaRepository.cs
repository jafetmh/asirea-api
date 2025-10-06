using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class NoticiaRepository : INoticiaRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public NoticiaRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<NoticiaResponseDTO>>> GetAllNoticias()
        {
            try
            {
                var noticias = await _context.Noticias
                    .OrderByDescending(n => n.FechaCreacion)
                    .ToListAsync();
                if (noticias == null)
                    return ResponseResult.Result<IEnumerable<NoticiaResponseDTO>>(false, "No se encontraron noticias");

                var noticiasDTO = noticias.Select(n => new NoticiaResponseDTO
                {
                    Id = n.Id,
                    Titulo = n.Titulo,
                    Descripcion = n.Descripcion,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(n.Imagen),
                    FechaCreacion = n.FechaCreacion,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(n.Documento)
                });
                return ResponseResult.Result(true, default, noticiasDTO.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<NoticiaResponseDTO>> GetNoticiaById(int id)
        {
            try
            {
                var noticia = await _context.Noticias.FindAsync(id);
                if (noticia == null)
                    return ResponseResult.Result<NoticiaResponseDTO>(false, "Noticia no encontrada.");

                var noticiaDto = new NoticiaResponseDTO
                {
                    Id = noticia.Id,
                    Titulo = noticia.Titulo,
                    Descripcion = noticia.Descripcion,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(noticia.Imagen),
                    FechaCreacion = noticia.FechaCreacion,
                    DocumentoUrl = noticia.Documento
                };
                return ResponseResult.Result(true, default, noticiaDto);
            }
            catch { throw; }
        }

        public async Task<Response<Noticia>> CreateNoticia(NoticiaDTO noticiaDto)
        {
            try
            {
                string? rutaImagen = null;
                if (noticiaDto.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(noticiaDto.ImagenArchivo);
                }

                var noticia = new Noticia
                {
                    Titulo = noticiaDto.Titulo,
                    Descripcion = noticiaDto.Descripcion,
                    Imagen = rutaImagen ?? string.Empty,
                    FechaCreacion = DateTime.Now,
                };

                _context.Noticias.Add(noticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Noticia>(false, "Ha ocurrido un error al crear la noticia.");
                return ResponseResult.Result(true, default, noticia);
            }
            catch { throw; }
        }

        public async Task<Response<Noticia>> UpdateNoticia(int id, NoticiaDTO noticiaDto)
        {
            try
            {
                var existingNoticia = await _context.Noticias.FindAsync(id);
                if (existingNoticia == null)
                    return ResponseResult.Result<Noticia>(false, "Noticia no encontrada.");

                existingNoticia.Titulo = noticiaDto.Titulo;
                existingNoticia.Descripcion = noticiaDto.Descripcion;
                if (noticiaDto.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        noticiaDto.ImagenArchivo,
                        existingNoticia.Imagen
                    );

                    if (nuevaRuta != null)
                        existingNoticia.Imagen = nuevaRuta;
                }

               // _context.Noticias.Update(existingNoticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Noticia>(false, "Ha ocurrido un error al actualizar la noticia.");
                return ResponseResult.Result(true, default, existingNoticia);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteNoticia(int id)
        {
            try
            {
                var noticia = await _context.Noticias.FindAsync(id);
                if (noticia == null)
                    return ResponseResult.Result(false, "Noticia no encontrada.", false);

                _archivoService.EliminarArchivo(noticia.Imagen);
                _context.Noticias.Remove(noticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar la noticia.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
