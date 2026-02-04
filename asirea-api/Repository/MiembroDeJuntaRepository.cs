using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class MiembroDeJuntaRepository : IMiembroDeJuntaRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public MiembroDeJuntaRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<MiembroDeJunta>>> GetMiembrosDeJuntaActivos()
        {
            try
            {
                var miembros = await _context.MiembrosDeJunta
                    .Where(m => m.Activo)
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();

                if (miembros == null)
                    return ResponseResult.Result<IEnumerable<MiembroDeJunta>>(false, "No se encontraron miembros de junta activos");

                foreach (var miembro in miembros)
                {
                    miembro.Foto = _archivoService.ObtenerUrlCompleta(miembro.Foto);
                }

                return ResponseResult.Result(true, default, miembros.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<IEnumerable<MiembroDeJunta>>> GetMiembrosDeJuntaInactivos()
        {
            try
            {
                var miembros = await _context.MiembrosDeJunta
                    .Where(m => !m.Activo)
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();

                if (miembros == null)
                    return ResponseResult.Result<IEnumerable<MiembroDeJunta>>(false, "No se encontraron miembros de junta inactivos");

                foreach (var miembro in miembros)
                {
                    miembro.Foto = _archivoService.ObtenerUrlCompleta(miembro.Foto);
                }

                return ResponseResult.Result(true, default, miembros.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<MiembroDeJunta>> GetMiembroDeJuntaById(int id)
        {
            try
            {
                MiembroDeJunta miembro = await _context.MiembrosDeJunta.FindAsync(id);
                if (miembro == null)
                    return ResponseResult.Result<MiembroDeJunta>(false, "Miembro de junta no encontrado.");

                miembro.Foto = _archivoService.ObtenerUrlCompleta(miembro.Foto);
                return ResponseResult.Result(true, default, miembro);
            }
            catch { throw; }
        }

        public async Task<Response<MiembroDeJunta>> CreateMiembroDeJunta(MiembroDeJuntaRequestDTO miembroRequestDTO)
        {
            try
            {
                string? rutaFoto = null;
                if (miembroRequestDTO.FotoArchivo != null)
                {
                    rutaFoto = await _archivoService.GuardarImagenAsync(miembroRequestDTO.FotoArchivo);
                }

                MiembroDeJunta miembro = new MiembroDeJunta
                {
                    Foto = rutaFoto,
                    Nombre = miembroRequestDTO.Nombre,
                    Ocupacion = miembroRequestDTO.Ocupacion,
                    Puesto = miembroRequestDTO.Puesto,
                    FechaRegistro = DateTime.UtcNow
                };

                _context.MiembrosDeJunta.Add(miembro);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<MiembroDeJunta>(false, "Ha ocurrido un error al crear el miembro de junta.");

                return ResponseResult.Result(true, default, miembro);
            }
            catch { throw; }
        }

        public async Task<Response<MiembroDeJunta>> UpdateMiembroDeJunta(int id, MiembroDeJuntaRequestDTO miembroRequestDTO)
        {
            try
            {
                var existingMiembro = await _context.MiembrosDeJunta.FindAsync(id);
                if (existingMiembro == null)
                    return ResponseResult.Result<MiembroDeJunta>(false, "Miembro de junta no encontrado.");

                existingMiembro.Nombre = miembroRequestDTO.Nombre;
                existingMiembro.Ocupacion = miembroRequestDTO.Ocupacion;
                existingMiembro.Puesto = miembroRequestDTO.Puesto;

                if (miembroRequestDTO.FotoArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        miembroRequestDTO.FotoArchivo,
                        existingMiembro.Foto
                    );

                    if (nuevaRuta != null)
                        existingMiembro.Foto = nuevaRuta;
                }

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<MiembroDeJunta>(false, "Ha ocurrido un error al actualizar el miembro de junta.");

                existingMiembro.Foto = _archivoService.ObtenerUrlCompleta(existingMiembro.Foto);
                return ResponseResult.Result(true, default, existingMiembro);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteMiembroDeJunta(int id)
        {
            try
            {
                var miembro = await _context.MiembrosDeJunta.FindAsync(id);
                if (miembro == null)
                    return ResponseResult.Result(false, "Miembro de junta no encontrado.", false);

                // Eliminar foto de perfil para ahorrar espacio
                if (!string.IsNullOrEmpty(miembro.Foto))
                {
                    _archivoService.EliminarArchivo(miembro.Foto);
                    miembro.Foto = null;
                }

                // Soft delete
                miembro.Activo = false;
                miembro.FechaInactivo = DateTime.UtcNow;

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el miembro de junta.", false);

                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
