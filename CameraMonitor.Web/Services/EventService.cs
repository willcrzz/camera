using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext _context;

        public EventService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            return await _context.Events
                .Include(e => e.Camera)
                .OrderByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        public async Task<List<Event>> GetEventsByCameraAsync(int cameraId)
        {
            return await _context.Events
                .Include(e => e.Camera)
                .Where(e => e.CameraId == cameraId)
                .OrderByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        public async Task<List<Event>> GetEventsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Events
                .Include(e => e.Camera)
                .Where(e => e.Timestamp >= start && e.Timestamp <= end)
                .OrderByDescending(e => e.Timestamp)
                .ToListAsync();
        }

        public async Task<Event> CreateEventAsync(Event evt)
        {
            evt.Timestamp = DateTime.UtcNow;
            _context.Events.Add(evt);
            await _context.SaveChangesAsync();
            return evt;
        }

        public async Task<List<Event>> GetRecentEventsAsync(int count = 10)
        {
            return await _context.Events
                .Include(e => e.Camera)
                .OrderByDescending(e => e.Timestamp)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetActiveAlertsCountAsync()
        {
            var lastHour = DateTime.UtcNow.AddHours(-1);
            return await _context.Events
                .Where(e => e.Timestamp >= lastHour)
                .CountAsync();
        }
    }
}
