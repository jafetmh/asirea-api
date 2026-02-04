using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class ProyectoRepository : IProyectoRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public ProyectoRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllProyectos()
        {
            try
            {
                var proyectos = await _context.Proyectos
                    .OrderByDescending(p => p.FechaCreacion)
                    .ToListAsync();
                if (proyectos == null)
                    return ResponseResult.Result<IEnumerable<PublicacionResponseDTO>>(false, "No se encontraron proyectos");

                var proyectos_data = proyectos.Select(n => new PublicacionResponseDTO
                {
                    Id = n.Id,
                    Titulo = n.Titulo,
                    Descripcion = n.Descripcion,
                    Categoria = n.Categoria,
                    Importante = n.Importante ?? false,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(n.Imagen),
                    FechaCreacion = n.FechaCreacion,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(n.Documento)
                });
                return ResponseResult.Result(true, default, proyectos_data.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> GetProyectoById(int id)
        {
            try
            {
                var proyecto = await _context.Proyectos.FindAsync(id);
                if (proyecto == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Proyecto no encontrado.");

                PublicacionResponseDTO proyectoResponse = new PublicacionResponseDTO()
                {
                    Id = proyecto.Id,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(proyecto.Imagen),
                    Titulo = proyecto.Titulo,
                    Descripcion = proyecto.Descripcion,
                    Categoria = proyecto.Categoria,
                    Importante = proyecto.Importante ?? false,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(proyecto.Documento),
                    FechaCreacion = proyecto.FechaCreacion,
                };
                return ResponseResult.Result(true, default, proyectoResponse);
            }
            catch { throw; }
        }

        public async Task<Response<Proyecto>> CreateProyecto(PublicacionRequestDTO requestDTO)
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

                var proyecto = new Proyecto
                {
                    Titulo = requestDTO.Titulo,
                    Descripcion = requestDTO.Descripcion,
                    Categoria = requestDTO.Categoria,
                    Importante = requestDTO.Importante,
                    Imagen = rutaImagen ?? string.Empty,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.UtcNow,
                };

                _context.Proyectos.Add(proyecto);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Proyecto>(false, "Ha ocurrido un error al crear el proyecto.");
                return ResponseResult.Result(true, default, proyecto);
            }
            catch { throw; }
        }

        public async Task<Response<Proyecto>> UpdateProyecto(int id, PublicacionRequestDTO requestDTO)
        {
            try
            {
                var existingProyecto = await _context.Proyectos.FindAsync(id);
                if (existingProyecto == null)
                    return ResponseResult.Result<Proyecto>(false, "Proyecto no encontrado.");

                existingProyecto.Titulo = requestDTO.Titulo;
                existingProyecto.Descripcion = requestDTO.Descripcion;
                existingProyecto.Importante = requestDTO.Importante;
                if (requestDTO.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        requestDTO.ImagenArchivo,
                        existingProyecto.Imagen
                    );

                    if (nuevaRuta != null)
                        existingProyecto.Imagen = _archivoService.ObtenerUrlCompleta(nuevaRuta);
                }

                if (requestDTO.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        requestDTO.DocumentoArchivo,
                        existingProyecto.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingProyecto.Documento = _archivoService.ObtenerUrlCompleta(nuevaRutaDocumento);
                }
                else if (requestDTO.EliminarDocumento == true && !string.IsNullOrEmpty(existingProyecto.Documento))
                {
                    _archivoService.EliminarArchivo(existingProyecto.Documento);
                    existingProyecto.Documento = null;
                }

                // _context.Proyectos.Update(existingProyecto);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Proyecto>(false, "Ha ocurrido un error al actualizar el proyecto.");
                return ResponseResult.Result(true, default, existingProyecto);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteProyecto(int id)
        {
            try
            {
                var proyecto = await _context.Proyectos.FindAsync(id);
                if (proyecto == null)
                    return ResponseResult.Result(false, "Proyecto no encontrado.", false);

                _archivoService.EliminarArchivo(proyecto.Imagen);
                _archivoService.EliminarArchivo(proyecto.Documento);
                _context.Proyectos.Remove(proyecto);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result(false, "Error al eliminar proyecto.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
