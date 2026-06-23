using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class CapturesController : Controller
    {
        private readonly ICapturesService _capturesService;
        private readonly ILogger<CapturesController> _logger;

        public CapturesController(ICapturesService capturesService, ILogger<CapturesController> logger)
        {
            _capturesService = capturesService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var captures = await _capturesService.GetAllCapturesAsync();
                return View(captures);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar capturas");
                TempData["Error"] = "Erro ao carregar capturas.";
                return View(new List<CameraMonitor.Web.Models.Capture>());
            }
        }

        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var capture = await _capturesService.GetCaptureByIdAsync(id);
                if (capture == null) return NotFound();

                if (!System.IO.File.Exists(capture.FilePath))
                    return NotFound("Arquivo não encontrado");

                var stream = new FileStream(capture.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
                var fileName = Path.GetFileName(capture.FilePath);
                return File(stream, "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao baixar captura {Id}", id);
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
                await _capturesService.DeleteCaptureAsync(id);
                TempData["Success"] = "Captura excluída com sucesso.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir captura {Id}", id);
                TempData["Error"] = "Erro ao excluir captura.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
