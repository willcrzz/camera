using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class MapController : Controller
    {
        private readonly ICameraService _cameraService;
        private readonly ILogger<MapController> _logger;

        public MapController(ICameraService cameraService, ILogger<MapController> logger)
        {
            _cameraService = cameraService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var cameras = await _cameraService.GetAllCamerasAsync();
                return View(cameras.Where(c => c.Latitude.HasValue && c.Longitude.HasValue).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar mapa");
                TempData["Error"] = "Erro ao carregar mapa.";
                return View(new List<CameraMonitor.Web.Models.Camera>());
            }
        }
    }
}
