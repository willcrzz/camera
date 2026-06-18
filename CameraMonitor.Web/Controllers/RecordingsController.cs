using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class RecordingsController : Controller
    {
        private readonly IRecordingsService _recordingsService;
        private readonly IStorageService _storageService;

        public RecordingsController(IRecordingsService recordingsService, IStorageService storageService)
        {
            _recordingsService = recordingsService;
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var recordings = await _recordingsService.GetAllRecordingsAsync();

            ViewBag.UsedSpace = _storageService.GetUsedSpace();
            ViewBag.AvailableSpace = _storageService.GetAvailableSpace();
            ViewBag.RetentionDays = _storageService.GetRetentionDays();

            return View(recordings);
        }

        public async Task<IActionResult> Download(int id)
        {
            var recording = await _recordingsService.GetRecordingByIdAsync(id);
            if (recording == null) return NotFound();

            if (!System.IO.File.Exists(recording.FilePath))
                return NotFound("Arquivo não encontrado");

            var bytes = await System.IO.File.ReadAllBytesAsync(recording.FilePath);
            var fileName = Path.GetFileName(recording.FilePath);
            return File(bytes, "application/octet-stream", fileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _recordingsService.DeleteRecordingAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
