using asirea_api.General;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.DTOs;
using asirea_api.Models.General;

namespace asirea_api.Services
{
    public class DocumentoService : IDocumentoService
    {
        private const long TamanoMaximoBytes = 10 * 1024 * 1024; // 10 MB
        private static readonly HashSet<string> ExtensionesPermitidas = [".pdf"];

        private readonly IDocumentoRepository _documentoRepository;
        private readonly IStorageService      _storageService;

        public DocumentoService(IDocumentoRepository documentoRepository, IStorageService storageService)
        {
            _documentoRepository = documentoRepository;
            _storageService      = storageService;
        }

        private static DocumentoDTO MapToDto(Documento d) => new()
        {
            Id          = d.Id,
            Nombre      = d.Nombre,
            Url         = d.Url,
            FechaSubida = d.FechaSubida,
        };

        // ── Consultas ────────────────────────────────────────────────────────

        public async Task<Response<IEnumerable<DocumentoDTO>>> ObtenerPorPublicacionAsync(int publicacionId)
        {
            if (!await _documentoRepository.PublicacionExisteAsync(publicacionId))
                return ResponseResult.Result<IEnumerable<DocumentoDTO>>(false, "Publicación no encontrada.");

            var documentos = await _documentoRepository.GetByPublicacionIdAsync(publicacionId);
            return ResponseResult.Result(true, default, documentos.Select(MapToDto));
        }

        // ── Agregar ──────────────────────────────────────────────────────────

        public async Task<Response<DocumentoDTO>> AgregarAsync(int publicacionId, IFormFile archivo)
        {
            if (!await _documentoRepository.PublicacionExisteAsync(publicacionId))
                return ResponseResult.Result<DocumentoDTO>(false, "Publicación no encontrada.");

            var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(ext))
                return ResponseResult.Result<DocumentoDTO>(false,
                    $"Formato no permitido. Extensiones aceptadas: {string.Join(", ", ExtensionesPermitidas)}");

            if (archivo.Length == 0)
                return ResponseResult.Result<DocumentoDTO>(false, "El archivo está vacío.");

            if (archivo.Length > TamanoMaximoBytes)
                return ResponseResult.Result<DocumentoDTO>(false, "El archivo excede el tamaño máximo permitido (10 MB).");

            var url = await _storageService.GuardarDocumentoAsync(archivo);

            var documento = new Documento
            {
                Nombre        = Path.GetFileNameWithoutExtension(archivo.FileName),
                Url           = url,
                TipoMime      = archivo.ContentType,
                TamanoBytes   = archivo.Length,
                FechaSubida   = DateTime.UtcNow,
                PublicacionId = publicacionId,
            };

            await _documentoRepository.AddAsync(documento);
            return ResponseResult.Result(true, default, MapToDto(documento));
        }

        // ── Eliminar ─────────────────────────────────────────────────────────

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var documento = await _documentoRepository.GetByIdAsync(id);

            if (documento is null)
                return ResponseResult.Result(false, "Documento no encontrado.", false);

            await _storageService.EliminarArchivoAsync(documento.Url);
            await _documentoRepository.DeleteAsync(documento);

            return ResponseResult.Result(true, "Documento eliminado satisfactoriamente.", true);
        }
    }
}
