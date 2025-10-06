using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class InformeRepository : IInformeRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public InformeRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<Informe>>> GetAllInformes()
        {
            try
            {
                var informes = await _context.Informes
                    .OrderByDescending(i => i.FechaCreacion)
                    .ToListAsync();
                return ResponseResult.Result(true, default, informes.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Informe>> GetInformeById(int id)
        {
            try
            {
                var informe = await _context.Informes.FindAsync(id);
                if (informe == null)
                    return ResponseResult.Result<Informe>(false, "Informe no encontrado.");
                return ResponseResult.Result(true, default, informe);
            }
            catch { throw; }
        }

        public async Task<Response<Informe>> CreateInforme(InformeDTO informeDto)
        {
            try
            {
                string? rutaImagen = null;
                string? rutaDocumento = null;

                if (informeDto.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(informeDto.ImagenArchivo);
                }

                if (informeDto.DocumentoArchivo != null)
                {
                    rutaDocumento = await _archivoService.GuardarDocumentoAsync(informeDto.DocumentoArchivo);
                }

                var informe = new Informe
                {
                    Titulo = informeDto.Titulo,
                    Descripcion = informeDto.Descripcion,
                    Imagen = rutaImagen,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.Now,
                };

                _context.Informes.Add(informe);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Informe>(false, "Ha ocurrido un error al crear el informe.");
                return ResponseResult.Result(true, default, informe);
            }
            catch { throw; }
        }

        public async Task<Response<Informe>> UpdateInforme(int id, InformeDTO informeDto)
        {
            try
            {
                var existingInforme = await _context.Informes.FindAsync(id);
                if (existingInforme == null)
                    return ResponseResult.Result<Informe>(false, "Informe no encontrado.");

                existingInforme.Titulo = informeDto.Titulo;
                existingInforme.Descripcion = informeDto.Descripcion;

                if (informeDto.ImagenArchivo != null)
                {
                    var nuevaRutaImagen = await _archivoService.ActualizarImagenAsync(
                        informeDto.ImagenArchivo,
                        existingInforme.Imagen
                    );

                    if (nuevaRutaImagen != null)
                        existingInforme.Imagen = nuevaRutaImagen;
                }

                if (informeDto.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        informeDto.DocumentoArchivo,
                        existingInforme.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingInforme.Documento = nuevaRutaDocumento;
                }

                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Informe>(false, "Ha ocurrido un error al actualizar el informe.");
                return ResponseResult.Result(true, default, existingInforme);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteInforme(int id)
        {
            try
            {
                var informe = await _context.Informes.FindAsync(id);
                if (informe == null)
                    return ResponseResult.Result(false, "Informe no encontrado.", false);

                _archivoService.EliminarArchivo(informe.Imagen);
                _archivoService.EliminarArchivo(informe.Documento);

                _context.Informes.Remove(informe);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result(false, "Ha ocurrido un error al eliminar el informe.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
