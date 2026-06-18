using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class MapController : Controller
    {
        private readonly ICameraService _cameraService;

        public MapController(ICameraService cameraService)
        {
            _cameraService = cameraService;
        }

        public async Task<IActionResult> Index()
        {
            var cameras = await _cameraService.GetAllCamerasAsync();
            return View(cameras.Where(c => c.Latitude.HasValue && c.Longitude.HasValue).ToList());
        }
    }
}
