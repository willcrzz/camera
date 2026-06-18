using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public interface IEventService
    {
        Task<List<Event>> GetAllEventsAsync();
        Task<List<Event>> GetEventsByCameraAsync(int cameraId);
        Task<List<Event>> GetEventsByDateRangeAsync(DateTime start, DateTime end);
        Task<Event> CreateEventAsync(Event evt);
        Task<List<Event>> GetRecentEventsAsync(int count = 10);
        Task<int> GetActiveAlertsCountAsync();
    }
}
