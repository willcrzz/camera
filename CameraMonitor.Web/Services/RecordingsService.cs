using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class RecordingsService : IRecordingsService
    {
        private readonly ApplicationDbContext _context;

        public RecordingsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Recording>> GetAllRecordingsAsync()
        {
            return await _context.Recordings
                .Include(r => r.Camera)
                .OrderByDescending(r => r.StartTime)
                .ToListAsync();
        }

        public async Task<Recording?> GetRecordingByIdAsync(int id)
        {
            return await _context.Recordings.FindAsync(id);
        }

        public async Task<Recording> CreateRecordingAsync(Recording recording)
        {
            recording.CreatedAt = DateTime.UtcNow;
            _context.Recordings.Add(recording);
            await _context.SaveChangesAsync();
            return recording;
        }

        public async Task DeleteRecordingAsync(int id)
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
    }
}
