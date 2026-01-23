using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class PersonalRepository : IPersonalRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public PersonalRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<Personal>>> GetAllPersonal()
        {
            try
            {
                var personal = await _context.Personal
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                if (personal == null || !personal.Any())
                    return ResponseResult.Result<IEnumerable<Personal>>(false, "No se encontró personal");

                // Obtener URL completa para cada imagen
                foreach (var p in personal)
                {
                    p.Imagen = _archivoService.ObtenerUrlCompleta(p.Imagen);
                }

                return ResponseResult.Result(true, default, personal.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Personal>> GetPersonalById(int id)
        {
            try
            {
                Personal personal = await _context.Personal.FindAsync(id);
                if (personal == null)
                    return ResponseResult.Result<Personal>(false, "Personal no encontrado.");

                personal.Imagen = _archivoService.ObtenerUrlCompleta(personal.Imagen);
                return ResponseResult.Result(true, default, personal);
            }
            catch { throw; }
        }

        public async Task<Response<Personal>> CreatePersonal(PersonalRequestDTO personalRequestDTO)
        {
            try
            {
                string? rutaImagen = null;
                if (personalRequestDTO.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(personalRequestDTO.ImagenArchivo);
                }

                Personal personal = new Personal
                {
                    Imagen = rutaImagen,
                    Name = personalRequestDTO.Name,
                    Puesto = personalRequestDTO.Puesto,
                    Profesion = personalRequestDTO.Profesion,
                };

                _context.Personal.Add(personal);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<Personal>(false, "Ha ocurrido un error al crear el personal.");

                return ResponseResult.Result(true, default, personal);
            }
            catch { throw; }
        }

        public async Task<Response<Personal>> UpdatePersonal(int id, PersonalRequestDTO personalRequestDTO)
        {
            try
            {
                var existingPersonal = await _context.Personal.FindAsync(id);
                if (existingPersonal == null)
                    return ResponseResult.Result<Personal>(false, "Personal no encontrado.");

                existingPersonal.Name = personalRequestDTO.Name;
                existingPersonal.Puesto = personalRequestDTO.Puesto;
                existingPersonal.Profesion = personalRequestDTO.Profesion;

                if (personalRequestDTO.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        personalRequestDTO.ImagenArchivo,
                        existingPersonal.Imagen
                    );

                    if (nuevaRuta != null)
                        existingPersonal.Imagen = _archivoService.ObtenerUrlCompleta(nuevaRuta);
                }

                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result<Personal>(false, "Ha ocurrido un error al actualizar el personal.");

                return ResponseResult.Result(true, default, existingPersonal);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeletePersonal(int id)
        {
            try
            {
                var personal = await _context.Personal.FindAsync(id);
                if (personal == null)
                    return ResponseResult.Result(false, "Personal no encontrado.", false);

                if (!string.IsNullOrEmpty(personal.Imagen))
                {
                    _archivoService.EliminarArchivo(personal.Imagen);
                }

                _context.Personal.Remove(personal);
                int entries = await _context.SaveChangesAsync();

                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el personal.", false);

                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
