using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class AdministrativoRepository : IAdministrativoRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public AdministrativoRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<Administrativo>>> GetAdministrativosActivos()
        {
            try
            {
                var administrativos = await _context.Administrativos
                    .Where(a => a.Activo)
                    .OrderBy(a => a.Nombre)
                    .ToListAsync();

                if (administrativos == null)
                    return ResponseResult.Result<IEnumerable<Administrativo>>(false, "No se encontraron administrativos activos");

                foreach (var administrativo in administrativos)
                {
                    administrativo.Foto = _archivoService.ObtenerUrlCompleta(administrativo.Foto);
                }

                return ResponseResult.Result(true, default, administrativos.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<IEnumerable<Administrativo>>> GetAdministrativosInactivos()
        {
            try
            {
                var administrativos = await _context.Administrativos
                    .Where(a => !a.Activo)
                    .OrderBy(a => a.Nombre)
                    .ToListAsync();

                if (administrativos == null)
                    return ResponseResult.Result<IEnumerable<Administrativo>>(false, "No se encontraron administrativos inactivos");

                foreach (var administrativo in administrativos)
                {
                    administrativo.Foto = _archivoService.ObtenerUrlCompleta(administrativo.Foto);
                }

                return ResponseResult.Result(true, default, administrativos.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Administrativo>> GetAdministrativoById(int id)
        {
            try
            {
                Administrativo administrativo = await _context.Administrativos.FindAsync(id);
                if (administrativo == null)
                    return ResponseResult.Result<Administrativo>(false, "Administrativo no encontrado.");

                administrativo.Foto = _archivoService.ObtenerUrlCompleta(administrativo.Foto);
                return ResponseResult.Result(true, default, administrativo);
            }
            catch { throw; }
        }

        public async Task<Response<Administrativo>> CreateAdministrativo(AdministrativoRequestDTO administrativoRequestDTO)
        {
            try
            {
                string? rutaFoto = null;
                if (administrativoRequestDTO.FotoArchivo != null)
                {
                    rutaFoto = await _archivoService.GuardarImagenAsync(administrativoRequestDTO.FotoArchivo);
                }

                Administrativo administrativo = new Administrativo
                {
                    Foto = rutaFoto,
                    Nombre = administrativoRequestDTO.Nombre,
                    Ocupacion = administrativoRequestDTO.Ocupacion,
                    Puesto = administrativoRequestDTO.Puesto,
                    FechaRegistro = DateTime.UtcNow,
                    Activo = administrativoRequestDTO.Activo,
                };

                _context.Administrativos.Add(administrativo);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<Administrativo>(false, "Ha ocurrido un error al crear el administrativo.");

                return ResponseResult.Result(true, default, administrativo);
            }
            catch { throw; }
        }

        public async Task<Response<Administrativo>> UpdateAdministrativo(int id, AdministrativoRequestDTO administrativoRequestDTO)
        {
            try
            {
                var existingAdministrativo = await _context.Administrativos.FindAsync(id);
                if (existingAdministrativo == null)
                    return ResponseResult.Result<Administrativo>(false, "Administrativo no encontrado.");

                existingAdministrativo.Nombre = administrativoRequestDTO.Nombre;
                existingAdministrativo.Ocupacion = administrativoRequestDTO.Ocupacion;
                existingAdministrativo.Puesto = administrativoRequestDTO.Puesto;

                if (administrativoRequestDTO.FotoArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        administrativoRequestDTO.FotoArchivo,
                        existingAdministrativo.Foto
                    );

                    if (nuevaRuta != null)
                        existingAdministrativo.Foto = nuevaRuta;
                }

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<Administrativo>(false, "Ha ocurrido un error al actualizar el administrativo.");

                existingAdministrativo.Foto = _archivoService.ObtenerUrlCompleta(existingAdministrativo.Foto);
                return ResponseResult.Result(true, default, existingAdministrativo);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteAdministrativo(int id)
        {
            try
            {
                var administrativo = await _context.Administrativos.FindAsync(id);
                if (administrativo == null)
                    return ResponseResult.Result(false, "Administrativo no encontrado.", false);

                // Eliminar foto de perfil para ahorrar espacio
                if (!string.IsNullOrEmpty(administrativo.Foto))
                {
                    _archivoService.EliminarArchivo(administrativo.Foto);
                    administrativo.Foto = null;
                }

                // Soft delete
                administrativo.Activo = false;
                administrativo.FechaInactivo = DateTime.UtcNow;

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el administrativo.", false);

                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
