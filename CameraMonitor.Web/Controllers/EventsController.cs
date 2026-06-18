using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Models;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _eventService.GetAllEventsAsync();
            return View(events);
        }

        public async Task<IActionResult> History(DateTime? startDate, DateTime? endDate, int? cameraId, string? eventType)
        {
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.CameraId = cameraId;
            ViewBag.EventType = eventType;

            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            List<Event> events;
            if (cameraId.HasValue)
            {
                events = await _eventService.GetEventsByCameraAsync(cameraId.Value);
            }
            else
            {
                events = await _eventService.GetEventsByDateRangeAsync(start, end.AddDays(1));
            }

            if (!string.IsNullOrEmpty(eventType))
                events = events.Where(e => e.EventType == eventType).ToList();

            return View(events);
        }
    }
}
