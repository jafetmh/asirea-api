using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;
using Microsoft.EntityFrameworkCore;

namespace asirea_api.Repository
{
    public class FichaTecnicaRepository : IFichaTecnicaRepository
    {
        private readonly AsireaDbContext _context;
        private readonly IArchivoService _archivoService;

        public FichaTecnicaRepository(AsireaDbContext context, IArchivoService archivoService)
        {
            _context = context;
            _archivoService = archivoService;
        }

        public async Task<Response<IEnumerable<PublicacionResponseDTO>>> GetAllFichasTecnicas()
        {
            try
            {
                var fichasTecnicas = await _context.Fichastecnicas
                    .OrderByDescending(f => f.FechaCreacion)
                    .ToListAsync();
                if (fichasTecnicas == null)
                    return ResponseResult.Result<IEnumerable<PublicacionResponseDTO>>(false, "No se encontraron fichas técnicas");

                var fichasDTO = fichasTecnicas.Select(f => new PublicacionResponseDTO
                {
                    Id = f.Id,
                    Titulo = f.Titulo,
                    Descripcion = f.Descripcion,
                    Categoria = f.Categoria,
                    Importante = f.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(f.Imagen),
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(f.Documento),
                    FechaCreacion = f.FechaCreacion
                });

                return ResponseResult.Result(true, default, fichasDTO.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> GetFichaTecnicaById(int id)
        {
            try
            {
                var fichaTecnica = await _context.Fichastecnicas.FindAsync(id);
                if (fichaTecnica == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Ficha técnica no encontrada.");

                var fichaDTO = new PublicacionResponseDTO
                {
                    Id = fichaTecnica.Id,
                    Titulo = fichaTecnica.Titulo,
                    Descripcion = fichaTecnica.Descripcion,
                    Categoria = fichaTecnica.Categoria,
                    Importante = fichaTecnica.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(fichaTecnica.Imagen),
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(fichaTecnica.Documento),
                    FechaCreacion = fichaTecnica.FechaCreacion
                };

                return ResponseResult.Result(true, default, fichaDTO);
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> CreateFichaTecnica(PublicacionRequestDTO requestDTO)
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

                var fichaTecnica = new Fichatecnica
                {
                    Titulo = requestDTO.Titulo,
                    Descripcion = requestDTO.Descripcion,
                    Categoria = requestDTO.Categoria,
                    Importante = requestDTO.Importante,
                    Imagen = rutaImagen ?? string.Empty,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.UtcNow,
                };

                _context.Fichastecnicas.Add(fichaTecnica);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Ha ocurrido un error al crear la ficha técnica.");

                var fichaDTO = new PublicacionResponseDTO
                {
                    Id = fichaTecnica.Id,
                    Titulo = fichaTecnica.Titulo,
                    Descripcion = fichaTecnica.Descripcion,
                    Categoria = fichaTecnica.Categoria,
                    Importante = fichaTecnica.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(fichaTecnica.Imagen),
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(fichaTecnica.Documento),
                    FechaCreacion = fichaTecnica.FechaCreacion
                };

                return ResponseResult.Result(true, default, fichaDTO);
            }
            catch { throw; }
        }

        public async Task<Response<PublicacionResponseDTO>> UpdateFichaTecnica(int id, PublicacionRequestDTO requestDTO)
        {
            try
            {
                var existingFichaTecnica = await _context.Fichastecnicas.FindAsync(id);
                if (existingFichaTecnica == null)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Ficha técnica no encontrada.");

                existingFichaTecnica.Titulo = requestDTO.Titulo;
                existingFichaTecnica.Descripcion = requestDTO.Descripcion;
                existingFichaTecnica.Importante = requestDTO.Importante;
                if (requestDTO.ImagenArchivo != null)
                {
                    var nuevaRuta = await _archivoService.ActualizarImagenAsync(
                        requestDTO.ImagenArchivo,
                        existingFichaTecnica.Imagen
                    );

                    if (nuevaRuta != null)
                        existingFichaTecnica.Imagen = _archivoService.ObtenerUrlCompleta(nuevaRuta);
                }

                if (requestDTO.DocumentoArchivo != null)
                {
                    var nuevaRutaDocumento = await _archivoService.ActualizarDocumentoAsync(
                        requestDTO.DocumentoArchivo,
                        existingFichaTecnica.Documento
                    );

                    if (nuevaRutaDocumento != null)
                        existingFichaTecnica.Documento = _archivoService.ObtenerUrlCompleta(nuevaRutaDocumento);
                }
                else if (requestDTO.EliminarDocumento == true && !string.IsNullOrEmpty(existingFichaTecnica.Documento))
                {
                    _archivoService.EliminarArchivo(existingFichaTecnica.Documento);
                    existingFichaTecnica.Documento = null;
                }

                // _context.Fichastecnicas.Update(existingFichaTecnica);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<PublicacionResponseDTO>(false, "Ha ocurrido un error al actualizar la ficha técnica.");

                var fichaDTO = new PublicacionResponseDTO
                {
                    Id = existingFichaTecnica.Id,
                    Titulo = existingFichaTecnica.Titulo,
                    Descripcion = existingFichaTecnica.Descripcion,
                    Categoria = existingFichaTecnica.Categoria,
                    Importante = existingFichaTecnica.Importante,
                    ImagenUrl = _archivoService.ObtenerUrlCompleta(existingFichaTecnica.Imagen),
                    DocumentoUrl = _archivoService.ObtenerUrlCompleta(existingFichaTecnica.Documento),
                    FechaCreacion = existingFichaTecnica.FechaCreacion
                };

                return ResponseResult.Result(true, default, fichaDTO);
            }
            catch { throw; }
        }

        public async Task<Response<bool>> DeleteFichaTecnica(int id)
        {
            try
            {
                var fichaTecnica = await _context.Fichastecnicas.FindAsync(id);
                if (fichaTecnica == null)
                    return ResponseResult.Result(false, "Ficha técnica no encontrada.", false);

                _archivoService.EliminarArchivo(fichaTecnica.Imagen);
                _archivoService.EliminarArchivo(fichaTecnica.Documento);
                _context.Fichastecnicas.Remove(fichaTecnica);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result(false, "Error al eliminar ficha técnica.", false);
                return ResponseResult.Result(true, default, true);
            }
            catch { throw; }
        }
    }
}
