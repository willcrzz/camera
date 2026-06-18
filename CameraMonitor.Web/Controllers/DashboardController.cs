using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Models.ViewModels;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ICameraService _cameraService;
        private readonly IEventService _eventService;

        public DashboardController(ICameraService cameraService, IEventService eventService)
        {
            _cameraService = cameraService;
            _eventService = eventService;
        }

        public async Task<IActionResult> Index()
        {
            var cameras = await _cameraService.GetAllCamerasAsync();
            var recentEvents = await _eventService.GetRecentEventsAsync(10);
            var model = new DashboardViewModel
            {
                TotalCameras = cameras.Count,
                CamerasOnline = cameras.Count(c => c.IsOnline),
                CamerasOffline = cameras.Count(c => !c.IsOnline),
                ActiveAlerts = await _eventService.GetActiveAlertsCountAsync(),
                RecentEvents = recentEvents,
                Cameras = cameras
            };
            return View(model);
        }
    }
}
