using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class ColaboradorRepository : IColaboradorRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public ColaboradorRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<Colaborador>>> GetAllColaboradores()
        {
            try
            {
                var colaboradores = await _context.Colaboradores
                    .OrderByDescending(c => c.FechaCreacion)
                    .ToListAsync();
                return ResponseResult.Result(true, default, colaboradores.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Colaborador>> GetColaboradorById(int id)
        {
            try
            {
                var colaborador = await _context.Colaboradores.FindAsync(id);
                if (colaborador == null)
                    return ResponseResult.Result<Colaborador>(false, "Colaborador no encontrado.");
                return ResponseResult.Result(true, default, colaborador);
            }
            catch { throw; }
        }

        public async Task<Response<Colaborador>> CreateColaborador(ColaboradorDTO colaboradorDto)
        {
            try
            {
                string? rutaImagen = null;

                if (colaboradorDto.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(colaboradorDto.ImagenArchivo);
                }

                var colaborador = new Colaborador
                {
                    Titulo = colaboradorDto.Titulo,
                    Descripcion = colaboradorDto.Descripcion,
                    Imagen = rutaImagen ?? string.Empty,
                    FechaCreacion = DateTime.Now,
                };

                _context.Colaboradores.Add(colaborador);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Colaborador>(false, "Ha ocurrido un error al crear el colaborador.");
                return ResponseResult.Result(true, default, colaborador);
            }
            catch { throw; }
        }

        public async Task<Response<Colaborador>> UpdateColaborador(int id, ColaboradorDTO colaboradorDto)
        {
            try
            {
                var existingColaborador = await _context.Colaboradores.FindAsync(id);
                if (existingColaborador == null)
                    return ResponseResult.Result<Colaborador>(false, "Colaborador no encontrado.");

                existingColaborador.Titulo = colaboradorDto.Titulo;
                existingColaborador.Descripcion = colaboradorDto.Descripcion;

                if (colaboradorDto.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        colaboradorDto.ImagenArchivo,
                        existingColaborador.Imagen
                    );

                    if (nuevaRuta != null)
                        existingColaborador.Imagen = nuevaRuta;
                }

                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Colaborador>(false, "Ha ocurrido un error al actualizar el colaborador.");
                return ResponseResult.Result(true, default, existingColaborador);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteColaborador(int id)
        {
            try
            {
                var colaborador = await _context.Colaboradores.FindAsync(id);
                if (colaborador == null)
                    return ResponseResult.Result(false, "Colaborador no encontrado.", false);

                _archivoService.EliminarArchivo(colaborador.Imagen);
                _context.Colaboradores.Remove(colaborador);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el colaborador.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
