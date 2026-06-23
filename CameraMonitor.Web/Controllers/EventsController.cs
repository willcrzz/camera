using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IEventService eventService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var events = await _eventService.GetAllEventsAsync();
                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar eventos");
                TempData["Error"] = "Erro ao carregar eventos.";
                return View(new List<CameraMonitor.Web.Models.Event>());
            }
        }

        public async Task<IActionResult> History(DateTime? startDate, DateTime? endDate, int? cameraId, string? eventType)
        {
            try
            {
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                ViewBag.CameraId = cameraId;
                ViewBag.EventType = eventType;

                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;

                List<CameraMonitor.Web.Models.Event> events;
                if (cameraId.HasValue)
                {
                    if (!string.IsNullOrEmpty(eventType))
                        events = await _eventService.GetEventsByCameraAsync(cameraId.Value)
                            .ContinueWith(t => t.Result.Where(e => e.EventType == eventType).ToList());
                    else
                        events = await _eventService.GetEventsByCameraAsync(cameraId.Value);
                }
                else
                {
                    events = await _eventService.GetEventsByDateRangeAsync(start, end.AddDays(1));
                    if (!string.IsNullOrEmpty(eventType))
                        events = events.Where(e => e.EventType == eventType).ToList();
                }

                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar histórico de eventos");
                TempData["Error"] = "Erro ao carregar histórico.";
                return View(new List<CameraMonitor.Web.Models.Event>());
            }
        }
    }
}
