using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class CapturesController : Controller
    {
        private readonly ICapturesService _capturesService;

        public CapturesController(ICapturesService capturesService)
        {
            _capturesService = capturesService;
        }

        public async Task<IActionResult> Index()
        {
            var captures = await _capturesService.GetAllCapturesAsync();
            return View(captures);
        }

        public async Task<IActionResult> Download(int id)
        {
            var capture = await _capturesService.GetCaptureByIdAsync(id);
            if (capture == null) return NotFound();

            if (!System.IO.File.Exists(capture.FilePath))
                return NotFound("Arquivo não encontrado");

            var bytes = await System.IO.File.ReadAllBytesAsync(capture.FilePath);
            var fileName = Path.GetFileName(capture.FilePath);
            return File(bytes, "application/octet-stream", fileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _capturesService.DeleteCaptureAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
