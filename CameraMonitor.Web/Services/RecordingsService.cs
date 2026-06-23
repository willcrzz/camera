using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class RecordingsService : IRecordingsService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RecordingsService> _logger;

        public RecordingsService(ApplicationDbContext context, ILogger<RecordingsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Recording>> GetAllRecordingsAsync()
        {
            try
            {
                return await _context.Recordings
                    .Include(r => r.Camera)
                    .OrderByDescending(r => r.StartTime)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar gravações");
                return new List<Recording>();
            }
        }

        public async Task<Recording?> GetRecordingByIdAsync(int id)
        {
            try
            {
                return await _context.Recordings.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar gravação {Id}", id);
                return null;
            }
        }

        public async Task<Recording> CreateRecordingAsync(Recording recording)
        {
            try
            {
                recording.CreatedAt = DateTime.UtcNow;
                _context.Recordings.Add(recording);
                await _context.SaveChangesAsync();
                return recording;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar gravação");
                throw;
            }
        }

        public async Task DeleteRecordingAsync(int id)
        {
            try
            {
                var recording = await _context.Recordings.FindAsync(id);
                if (recording != null)
                {
                    if (System.IO.File.Exists(recording.FilePath))
                        System.IO.File.Delete(recording.FilePath);
                    _context.Recordings.Remove(recording);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir gravação {Id}", id);
                throw;
            }
        }
    }
}
