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
        public async Task<Response<Fichatecnica>> CreateFichaTecnica(FichaTecnicaDTO fichaTecnica)
        {
            try
            {
                string? rutaImagen = null;
                string? rutaDocumento = null;

                if (fichaTecnica.ImagenArchivo != null)
                {
                    rutaImagen = await _archivoService.GuardarImagenAsync(fichaTecnica.ImagenArchivo);
                }

                if (fichaTecnica.DocumentoArchivo != null)
                {
                    rutaDocumento = await _archivoService.GuardarDocumentoAsync(fichaTecnica.DocumentoArchivo);
                }

                var newfichaTecnica = new Fichatecnica
                {
                    Titulo = fichaTecnica.Titulo,
                    Descripcion = fichaTecnica.Descripcion,
                    Imagen = rutaImagen,
                    Documento = rutaDocumento,
                    FechaCreacion = DateTime.Now,
                };

                _context.Fichastecnicas.Add(newfichaTecnica);
                int entries = await _context.SaveChangesAsync();
                if (entries == 0)
                    return ResponseResult.Result<Fichatecnica>(false, "Ha ocurrido un error al crear la ficha tecnica.");
                return ResponseResult.Result(true, default, newfichaTecnica);
            }
            catch { throw; }
        }

        public Task<Response<bool>> DeleteFichaTecnica(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<IEnumerable<Fichatecnica>>> GetAllFichasTecnicas()
        {
            try
            {
                var fichasTecnicas = await _context.Fichastecnicas
                    .OrderByDescending(i => i.FechaCreacion)
                    .ToListAsync();
                return ResponseResult.Result(true, default, fichasTecnicas.AsEnumerable());
            }
            catch { throw; }
        }

        public async Task<Response<Fichatecnica>> GetFichaTecnicaById(int id)
        {
            try
            {
                var fichaTecnica = await _context.Fichastecnicas.FindAsync(id);
                if (fichaTecnica == null)
                    return ResponseResult.Result<Fichatecnica>(false, "Ficha tecnica no encontrado.");
                return ResponseResult.Result(true, default, fichaTecnica);
            }
            catch { throw; }
        }

        public Task<Response<Fichatecnica>> UpdateFichaTecnica(int id, FichaTecnicaDTO fichaTecnica)
        {
            throw new NotImplementedException();
        }
    }
}
