using asirea_api.IServices;

namespace asirea_api.Services
{
    public class ArchivoService : IArchivoService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ArchivoService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public ArchivoService(IWebHostEnvironment env, ILogger<ArchivoService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GuardarImagenAsync(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                throw new ArgumentException("Archivo inválido");

            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
                throw new InvalidOperationException("Formato de imagen no permitido");

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaCarpeta = Path.Combine(_env.WebRootPath, "uploads", "images");

            if (!Directory.Exists(rutaCarpeta))
                Directory.CreateDirectory(rutaCarpeta);

            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);


            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            return $"/uploads/images/{nombreArchivo}";
        }

        public async Task<string> GuardarDocumentoAsync(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                throw new ArgumentException("Archivo inválido");

            var extensionesPermitidas = new[] { ".pdf", ".doc", ".docx", ".xlsx" };
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
                throw new InvalidOperationException("Formato de documento no permitido");

            if (archivo.Length > 10 * 1024 * 1024)
                throw new InvalidOperationException("El archivo excede el tamaño máximo permitido");

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaCarpeta = Path.Combine(_env.WebRootPath, "uploads", "documentos");

            if (!Directory.Exists(rutaCarpeta))
                Directory.CreateDirectory(rutaCarpeta);

            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            return $"/uploads/documentos/{nombreArchivo}";
        }

        public async Task<string?> ActualizarImagenAsync(IFormFile? nuevoArchivo, string? rutaAnterior)
        {
            if (nuevoArchivo == null || nuevoArchivo.Length == 0)
                return rutaAnterior;

            var nuevaRuta = await GuardarImagenAsync(nuevoArchivo);

            if (!string.IsNullOrEmpty(rutaAnterior))
            {
                EliminarArchivo(rutaAnterior);
            }

            return nuevaRuta;
        }

        public async Task<string?> ActualizarDocumentoAsync(IFormFile? nuevoArchivo, string? rutaAnterior)
        {

            if (nuevoArchivo == null || nuevoArchivo.Length == 0)
                return rutaAnterior;

            var nuevaRuta = await GuardarDocumentoAsync(nuevoArchivo);

            if (!string.IsNullOrEmpty(rutaAnterior))
            {
                EliminarArchivo(rutaAnterior);
            }

            return nuevaRuta;
        }
        public void EliminarArchivo(string? ruta)
        {
            if (string.IsNullOrEmpty(ruta)) return;

            try
            {
                var rutaCompleta = Path.Combine(_env.WebRootPath, ruta.TrimStart('/'));

                if (File.Exists(rutaCompleta))
                {
                    File.Delete(rutaCompleta);
                    _logger.LogInformation("Archivo eliminado: {Ruta}", ruta);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar archivo: {Ruta}", ruta);
            }
        }

        public bool ArchivoExiste(string? ruta)
        {
            if (string.IsNullOrEmpty(ruta)) return false;

            var rutaCompleta = Path.Combine(_env.WebRootPath, ruta.TrimStart('/'));
            return File.Exists(rutaCompleta);
        }

        public string? ObtenerUrlCompleta(string? rutaRelativa)
        {
            if (string.IsNullOrEmpty(rutaRelativa))
                return null;

            var request = _httpContextAccessor.HttpContext?.Request;
            var baseUrl = $"{request?.Scheme}://{request?.Host}";

            return $"{baseUrl}{rutaRelativa}";
        }
    }
}

