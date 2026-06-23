using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class CapturesService : ICapturesService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CapturesService> _logger;

        public CapturesService(ApplicationDbContext context, ILogger<CapturesService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Capture>> GetAllCapturesAsync()
        {
            try
            {
                return await _context.Captures
                    .Include(c => c.Camera)
                    .OrderByDescending(c => c.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar capturas");
                return new List<Capture>();
            }
        }

        public async Task<Capture?> GetCaptureByIdAsync(int id)
        {
            try
            {
                return await _context.Captures.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar captura {Id}", id);
                return null;
            }
        }

        public async Task<Capture> CreateCaptureAsync(Capture capture)
        {
            try
            {
                capture.Timestamp = DateTime.UtcNow;
                _context.Captures.Add(capture);
                await _context.SaveChangesAsync();
                return capture;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar captura");
                throw;
            }
        }

        public async Task DeleteCaptureAsync(int id)
        {
            try
            {
                var capture = await _context.Captures.FindAsync(id);
                if (capture != null)
                {
                    if (System.IO.File.Exists(capture.FilePath))
                        System.IO.File.Delete(capture.FilePath);
                    if (!string.IsNullOrEmpty(capture.ThumbnailPath) && System.IO.File.Exists(capture.ThumbnailPath))
                        System.IO.File.Delete(capture.ThumbnailPath);
                    _context.Captures.Remove(capture);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir captura {Id}", id);
                throw;
            }
        }
    }
}
