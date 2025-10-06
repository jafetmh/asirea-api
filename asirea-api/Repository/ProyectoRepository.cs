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

        public async Task<Response<IEnumerable<Proyecto>>> GetAllProyectos()
        {
            try
            {
                var proyectos = await _context.Proyectos
                    .OrderByDescending(p => p.FechaCreacion)
                    .ToListAsync();
                return ResponseResult.Result(true, default, proyectos.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Proyecto>> GetProyectoById(int id)
        {
            try
            {
                var proyecto = await _context.Proyectos.FindAsync(id);
                if (proyecto == null)
                    return ResponseResult.Result<Proyecto>(false, "Proyecto no encontrado.");
                return ResponseResult.Result(true, default, proyecto);
            }
            catch { throw; }
        }

        public async Task<Response<Proyecto>> CreateProyecto(ProyectoDTO proyectoDto)
        {
            try
            {
                string? rutaImagen = null;
                string? rutaDocumento = null;

                if (proyectoDto.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(proyectoDto.ImagenArchivo);
                }

                if (proyectoDto.DocumentoArchivo != null)
                {
                    rutaDocumento = await _archivoService.GuardarDocumentoAsync(proyectoDto.DocumentoArchivo);
                }

                var proyecto = new Proyecto
                {
                    Titulo = proyectoDto.Titulo,
                    Descripcion = proyectoDto.Descripcion,
                    Imagen = rutaImagen,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.Now,
                };

                _context.Proyectos.Add(proyecto);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Proyecto>(false, "Ha ocurrido un error al crear el proyecto.");
                return ResponseResult.Result(true, default, proyecto);
            }
            catch { throw; }
        }

        public async Task<Response<Proyecto>> UpdateProyecto(int id, ProyectoDTO proyectoDto)
        {
            try
            {
                var existingProyecto = await _context.Proyectos.FindAsync(id);
                if (existingProyecto == null)
                    return ResponseResult.Result<Proyecto>(false, "Proyecto no encontrado.");

                existingProyecto.Titulo = proyectoDto.Titulo;
                existingProyecto.Descripcion = proyectoDto.Descripcion;

                if (proyectoDto.ImagenArchivo != null)
                {
                    var nuevaRutaImagen = await _archivoService.ActualizarImagenAsync(
                        proyectoDto.ImagenArchivo,
                        existingProyecto.Imagen
                    );

                    if (nuevaRutaImagen != null)
                        existingProyecto.Imagen = nuevaRutaImagen;
                }

                if (proyectoDto.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        proyectoDto.DocumentoArchivo,
                        existingProyecto.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingProyecto.Documento = nuevaRutaDocumento;
                }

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
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el proyecto.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
