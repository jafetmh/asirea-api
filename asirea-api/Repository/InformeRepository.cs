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

        public async Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllInformes()
        {
            try
            {
                var informes = await _context.Informes
                    .OrderByDescending(i => i.FechaCreacion)
                    .ToListAsync();
                if (informes == null)
                    return ResponseResult.Result<IEnumerable<PublicacionResponseDTO>>(false, "No se encontraron informes");

                var Informes_data = informes.Select(n => new PublicacionResponseDTO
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
                return ResponseResult.Result(true, default, Informes_data.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> GetInformeById(int id)
        {
            try
            {
                var informe = await _context.Informes.FindAsync(id);
                if (informe == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Informe no encontrado.");

                var InformeDTO = new PublicacionResponseDTO
                {
                    Id = informe.Id,
                    Titulo = informe.Titulo,
                    Descripcion = informe.Descripcion,
                    Categoria = informe.Categoria,
                    Importante = informe.Importante ?? false,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(informe.Imagen),
                    FechaCreacion = informe.FechaCreacion,
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(informe.Documento)
                };
                return ResponseResult.Result(true, default, InformeDTO);
            }
            catch { throw; }
        }

        public async Task<Response<Informe>> CreateInforme(PublicacionRequestDTO requestDTO)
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

                var informe = new Informe
                {
                    Titulo = requestDTO.Titulo,
                    Descripcion = requestDTO.Descripcion,
                    Categoria = requestDTO.Categoria,
                    Importante = requestDTO.Importante,
                    Imagen = rutaImagen ?? string.Empty,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.UtcNow,
                };

                _context.Informes.Add(informe);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Informe>(false, "Ha ocurrido un error al crear el informe.");
                return ResponseResult.Result(true, default, informe);
            }
            catch { throw; }
        }

        public async Task<Response<Informe>> UpdateInforme(int id, PublicacionRequestDTO requestDTO)
        {
            try
            {
                var existingInforme = await _context.Informes.FindAsync(id);
                if (existingInforme == null)
                    return ResponseResult.Result<Informe>(false, "Informe no encontrado.");

                existingInforme.Titulo = requestDTO.Titulo;
                existingInforme.Descripcion = requestDTO.Descripcion;
                existingInforme.Categoria = requestDTO.Categoria;
                existingInforme.Importante = requestDTO.Importante;
                if (requestDTO.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        requestDTO.ImagenArchivo,
                        existingInforme.Imagen
                    );

                    if (nuevaRuta != null)
                        existingInforme.Imagen = _archivoService.ObtenerUrlCompleta(nuevaRuta);
                }

                if (requestDTO.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        requestDTO.DocumentoArchivo,
                        existingInforme.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingInforme.Documento = _archivoService.ObtenerUrlCompleta(nuevaRutaDocumento);
                }
                else if (requestDTO.EliminarDocumento == true && !string.IsNullOrEmpty(existingInforme.Documento))
                {
                    _archivoService.EliminarArchivo(existingInforme.Documento);
                    existingInforme.Documento = null;
                }

                // _context.Informes.Update(existingInforme);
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
                    return ResponseResult.Result(false, "Error al eliminar informe.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
