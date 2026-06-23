using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventService> _logger;

        public EventService(ApplicationDbContext context, ILogger<EventService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            try
            {
                return await _context.Events
                    .Include(e => e.Camera)
                    .OrderByDescending(e => e.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar eventos");
                return new List<Event>();
            }
        }

        public async Task<List<Event>> GetEventsByCameraAsync(int cameraId)
        {
            try
            {
                return await _context.Events
                    .Include(e => e.Camera)
                    .Where(e => e.CameraId == cameraId)
                    .OrderByDescending(e => e.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar eventos da câmera {CameraId}", cameraId);
                return new List<Event>();
            }
        }

        public async Task<List<Event>> GetEventsByDateRangeAsync(DateTime start, DateTime end)
        {
            try
            {
                return await _context.Events
                    .Include(e => e.Camera)
                    .Where(e => e.Timestamp >= start && e.Timestamp <= end)
                    .OrderByDescending(e => e.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar eventos por período");
                return new List<Event>();
            }
        }

        public async Task<Event> CreateEventAsync(Event evt)
        {
            try
            {
                evt.Timestamp = DateTime.UtcNow;
                _context.Events.Add(evt);
                await _context.SaveChangesAsync();
                return evt;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar evento");
                throw;
            }
        }

        public async Task<List<Event>> GetRecentEventsAsync(int count = 10)
        {
            try
            {
                return await _context.Events
                    .Include(e => e.Camera)
                    .OrderByDescending(e => e.Timestamp)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar eventos recentes");
                return new List<Event>();
            }
        }

        public async Task<int> GetActiveAlertsCountAsync()
        {
            try
            {
                var lastHour = DateTime.UtcNow.AddHours(-1);
                return await _context.Events
                    .Where(e => e.Timestamp >= lastHour)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao contar alertas ativos");
                return 0;
            }
        }
    }
}
