using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class MonitoringController : Controller
    {
        private readonly ICameraService _cameraService;

        public MonitoringController(ICameraService cameraService)
        {
            _cameraService = cameraService;
        }

        public async Task<IActionResult> Index(int layout = 4)
        {
            ViewBag.Layout = layout;
            var cameras = await _cameraService.GetAllCamerasAsync();
            return View(cameras);
        }
    }
}
