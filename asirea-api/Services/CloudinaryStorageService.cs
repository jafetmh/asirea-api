using asirea_api.IServices;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace asirea_api.Services
{
    public class CloudinaryStorageService : IStorageService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryStorageService> _logger;

        private const string CarpetaImagenes   = "asirea/images";
        private const string CarpetaDocumentos = "asirea/documentos";

        private static readonly HashSet<string> ExtensionesImagen =
            [".jpg", ".jpeg", ".png", ".gif", ".webp"];

        public CloudinaryStorageService(Cloudinary cloudinary, ILogger<CloudinaryStorageService> logger)
        {
            _cloudinary = cloudinary;
            _logger     = logger;
        }

        // ── Guardar ──────────────────────────────────────────────────────────

        public async Task<string> GuardarImagenAsync(IFormFile archivo)
        {
            ValidarArchivo(archivo, ExtensionesImagen, "imagen");

            using var stream = archivo.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File           = new FileDescription(archivo.FileName, stream),
                Folder         = CarpetaImagenes,
                UniqueFilename = true,
                Overwrite      = false,
                // Compresión automática aplicada al archivo almacenado.
                // FetchFormat("auto") permite que Cloudinary sirva WebP/AVIF
                // según el soporte del navegador en la entrega.
                Transformation = new Transformation().Quality("auto").FetchFormat("auto")
            };

            var resultado = await _cloudinary.UploadAsync(uploadParams);
            LanzarSiError(resultado.Error, "imagen");

            return resultado.SecureUrl.ToString();
        }

        public async Task<string> GuardarDocumentoAsync(IFormFile archivo)
        {
            using var stream = archivo.OpenReadStream();

            // Los PDFs se suben como Raw para evitar consumir transformaciones.
            // Cloudinary almacena el archivo tal cual y lo sirve directamente.
            var uploadParams = new RawUploadParams
            {
                File           = new FileDescription(archivo.FileName, stream),
                Folder         = CarpetaDocumentos,
                UniqueFilename = true,
                Overwrite      = false,
            };

            var resultado = await _cloudinary.UploadAsync(uploadParams);
            LanzarSiError(resultado.Error, "documento");

            return resultado.SecureUrl.ToString();
        }

        // ── Actualizar ───────────────────────────────────────────────────────

        public async Task<string?> ActualizarImagenAsync(IFormFile? nuevoArchivo, string? urlAnterior)
        {
            if (nuevoArchivo == null || nuevoArchivo.Length == 0)
                return urlAnterior;

            var nuevaUrl = await GuardarImagenAsync(nuevoArchivo);
            await EliminarArchivoAsync(urlAnterior);
            return nuevaUrl;
        }

        public async Task<string?> ActualizarDocumentoAsync(IFormFile? nuevoArchivo, string? urlAnterior)
        {
            if (nuevoArchivo == null || nuevoArchivo.Length == 0)
                return urlAnterior;

            var nuevaUrl = await GuardarDocumentoAsync(nuevoArchivo);
            await EliminarArchivoAsync(urlAnterior);
            return nuevaUrl;
        }

        // ── Eliminar ─────────────────────────────────────────────────────────

        public async Task EliminarArchivoAsync(string? url)
        {
            if (string.IsNullOrEmpty(url)) return;

            var (publicId, resourceType) = ExtraerPublicIdYTipo(url);
            if (publicId is null)
            {
                _logger.LogWarning("No se pudo extraer el PublicId de la URL: {Url}", url);
                return;
            }

            var deleteParams = new DeletionParams(publicId) { ResourceType = resourceType };
            var resultado    = await _cloudinary.DestroyAsync(deleteParams);

            if (resultado.Error is not null)
                _logger.LogError("Error al eliminar archivo de Cloudinary (PublicId: {Id}): {Error}",
                    publicId, resultado.Error.Message);
            else
                _logger.LogInformation("Archivo eliminado de Cloudinary (PublicId: {Id})", publicId);
        }

        // ── Helpers privados ─────────────────────────────────────────────────

        private static void ValidarArchivo(IFormFile archivo, HashSet<string> extensionesPermitidas, string tipo)
        {
            if (archivo == null || archivo.Length == 0)
                throw new ArgumentException($"El archivo de {tipo} es inválido o está vacío.");

            var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (!extensionesPermitidas.Contains(ext))
                throw new InvalidOperationException(
                    $"Formato de {tipo} no permitido. Extensiones aceptadas: {string.Join(", ", extensionesPermitidas)}");
        }

        private static void LanzarSiError(Error? error, string tipo)
        {
            if (error is not null)
                throw new InvalidOperationException($"Error de Cloudinary al subir {tipo}: {error.Message}");
        }

        private static (string? publicId, ResourceType resourceType) ExtraerPublicIdYTipo(string? url)
        {
            if (string.IsNullOrEmpty(url)) return (null, ResourceType.Image);

            bool esRaw        = url.Contains("/raw/upload/");
            var  resourceType = esRaw ? ResourceType.Raw : ResourceType.Image;
            var  marca        = esRaw ? "/raw/upload/" : "/image/upload/";

            var idx = url.IndexOf(marca);
            if (idx < 0) return (null, resourceType);

            var segmento = url[(idx + marca.Length)..];

            // Saltar segmento de versión (e.g. "v1234567890/")
            if (segmento.StartsWith("v"))
            {
                var barra = segmento.IndexOf('/');
                if (barra > 0 && segmento[1..barra].All(char.IsDigit))
                    segmento = segmento[(barra + 1)..];
            }

            // Para imágenes: quitar extensión. Para raw: conservarla (forma parte del public_id).
            if (!esRaw)
            {
                var punto = segmento.LastIndexOf('.');
                if (punto > 0) segmento = segmento[..punto];
            }

            return (segmento, resourceType);
        }
    }
}
