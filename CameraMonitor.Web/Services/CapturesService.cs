using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class CapturesService : ICapturesService
    {
        private readonly ApplicationDbContext _context;

        public CapturesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Capture>> GetAllCapturesAsync()
        {
            return await _context.Captures
                .Include(c => c.Camera)
                .OrderByDescending(c => c.Timestamp)
                .ToListAsync();
        }

        public async Task<Capture?> GetCaptureByIdAsync(int id)
        {
            return await _context.Captures.FindAsync(id);
        }

        public async Task<Capture> CreateCaptureAsync(Capture capture)
        {
            capture.Timestamp = DateTime.UtcNow;
            _context.Captures.Add(capture);
            await _context.SaveChangesAsync();
            return capture;
        }

        public async Task DeleteCaptureAsync(int id)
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
    }
}
