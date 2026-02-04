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

        public async Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllNoticias()
        {
            try
            {
                var noticias = await _context.Noticias
                    .OrderByDescending(n => n.FechaCreacion)
                    .ToListAsync();
                if (noticias == null)
                    return ResponseResult.Result<IEnumerable<PublicacionResponseDTO>>(false, "No se encontraron noticias");

                var noticiasDTO = noticias.Select(n => new PublicacionResponseDTO
                {
                    Id = n.Id,
                    Titulo = n.Titulo,
                    Descripcion = n.Descripcion,
                    Categoria = n.Categoria,
                    Importante = n.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(n.Imagen),
                    FechaCreacion = n.FechaCreacion,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(n.Documento)
                });
                return ResponseResult.Result(true, default, noticiasDTO.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> GetNoticiaById(int id)
        {
            try
            {
                var noticia = await _context.Noticias.FindAsync(id);
                if (noticia == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Noticia no encontrada.");

                var noticiaDto = new PublicacionResponseDTO
                {
                    Id = noticia.Id,
                    Titulo = noticia.Titulo,
                    Descripcion = noticia.Descripcion,
                    Categoria = noticia.Categoria,
                    Importante = noticia.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(noticia.Imagen),
                    FechaCreacion = noticia.FechaCreacion,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(noticia.Documento)
                };
                return ResponseResult.Result(true, default, noticiaDto);
            }
            catch { throw; }
        }

        public async Task<Response<Noticia>> CreateNoticia(PublicacionRequestDTO requestDTO)
        {
            try
            {
                string? rutaImagen = null;
                if (requestDTO.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(requestDTO.ImagenArchivo);
                }

                string? rutaDocumento = null;
                if (requestDTO.DocumentoArchivo != null)
                {
                    rutaDocumento = await _archivoService.GuardarDocumentoAsync(requestDTO.DocumentoArchivo);
                }

                var noticia = new Noticia
                {
                    Titulo = requestDTO.Titulo,
                    Descripcion = requestDTO.Descripcion,
                    Categoria = requestDTO.Categoria,
                    Importante = requestDTO.Importante,
                    Imagen = rutaImagen ?? string.Empty,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.UtcNow,
                };

                _context.Noticias.Add(noticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Noticia>(false, "Ha ocurrido un error al crear la noticia.");
                return ResponseResult.Result(true, default, noticia);
            }
            catch { throw; }
        }

        public async Task<Response<Noticia>> UpdateNoticia(int id, PublicacionRequestDTO requestDTO)
        {
            try
            {
                var existingNoticia = await _context.Noticias.FindAsync(id);
                if (existingNoticia == null)
                    return ResponseResult.Result<Noticia>(false, "Noticia no encontrada.");

                existingNoticia.Titulo = requestDTO.Titulo;
                existingNoticia.Descripcion = requestDTO.Descripcion;
                if (requestDTO.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        requestDTO.ImagenArchivo,
                        existingNoticia.Imagen
                    );

                    if (nuevaRuta != null)
                        existingNoticia.Imagen = _archivoService.ObtenerUrlCompleta(nuevaRuta);
                }
                existingNoticia.Importante = requestDTO.Importante;
                if (requestDTO.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        requestDTO.DocumentoArchivo,
                        existingNoticia.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingNoticia.Documento = _archivoService.ObtenerUrlCompleta(nuevaRutaDocumento);
                }
                else if (requestDTO.EliminarDocumento == true && !string.IsNullOrEmpty(existingNoticia.Documento))
                {
                    _archivoService.EliminarArchivo(existingNoticia.Documento);
                    existingNoticia.Documento = null;
                }

                // _context.Noticias.Update(existingNoticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Noticia>(false, "Ha ocurrido un error al actualizar la noticia.");
                return ResponseResult.Result(true, default, existingNoticia);
            }
            catch (Exception ex)
            {
                return ResponseResult.Result<Noticia>(false, ex.Message);
            }
        }

        public async Task<Response<Noticia>> DeleteNoticia(int id)
        {
            try
            {
                var noticia = await _context.Noticias.FindAsync(id);
                if (noticia == null)
                    return ResponseResult.Result<Noticia>(false, "Noticia no encontrada.");

                _archivoService.EliminarArchivo(noticia.Imagen);
                _archivoService.EliminarArchivo(noticia.Documento);
                _context.Noticias.Remove(noticia);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Noticia>(false, "Error al eliminar noticia.");
                return ResponseResult.Result(true, default, noticia);
            }
            catch { throw; }
        }
    }
}
