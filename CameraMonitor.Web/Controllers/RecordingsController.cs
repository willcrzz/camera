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
        private readonly ILogger<RecordingsController> _logger;

        public RecordingsController(IRecordingsService recordingsService, IStorageService storageService, ILogger<RecordingsController> logger)
        {
            _recordingsService = recordingsService;
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var recordings = await _recordingsService.GetAllRecordingsAsync();

                ViewBag.UsedSpace = _storageService.GetUsedSpace();
                ViewBag.AvailableSpace = _storageService.GetAvailableSpace();
                ViewBag.RetentionDays = _storageService.GetRetentionDays();

                return View(recordings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar gravações");
                TempData["Error"] = "Erro ao carregar gravações.";
                return View(new List<CameraMonitor.Web.Models.Recording>());
            }
        }

        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var recording = await _recordingsService.GetRecordingByIdAsync(id);
                if (recording == null) return NotFound();

                if (!System.IO.File.Exists(recording.FilePath))
                    return NotFound("Arquivo não encontrado");

                var stream = new FileStream(recording.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
                var fileName = Path.GetFileName(recording.FilePath);
                return File(stream, "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao baixar gravação {Id}", id);
                TempData["Error"] = "Erro ao baixar arquivo.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _recordingsService.DeleteRecordingAsync(id);
                TempData["Success"] = "Gravação excluída com sucesso.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir gravação {Id}", id);
                TempData["Error"] = "Erro ao excluir gravação.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
