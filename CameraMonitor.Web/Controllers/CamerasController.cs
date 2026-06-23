using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CameraMonitor.Web.Models;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize]
    public class CamerasController : Controller
    {
        private readonly ICameraService _cameraService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditService _auditService;
        private readonly ILogger<CamerasController> _logger;

        public CamerasController(
            ICameraService cameraService,
            UserManager<ApplicationUser> userManager,
            IAuditService auditService,
            ILogger<CamerasController> logger)
        {
            _cameraService = cameraService;
            _userManager = userManager;
            _auditService = auditService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var cameras = await _cameraService.GetAllCamerasAsync();
                return View(cameras);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar câmeras");
                TempData["Error"] = "Erro ao carregar câmeras.";
                return View(new List<Camera>());
            }
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Camera camera)
        {
            if (!ModelState.IsValid) return View(camera);
            try
            {
                var user = await _userManager.GetUserAsync(User);
                camera.UserId = user?.Id ?? "";

                await _cameraService.CreateCameraAsync(camera);
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                await _auditService.LogAsync(user?.Id ?? "", user?.FullName ?? "", "Criar Câmera", $"Câmera '{camera.Name}' criada", ip);

                TempData["Success"] = "Câmera criada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar câmera");
                ModelState.AddModelError(string.Empty, "Erro ao salvar câmera.");
                return View(camera);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var camera = await _cameraService.GetCameraByIdAsync(id);
                if (camera == null) return NotFound();
                camera.Password = "";
                return View(camera);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar câmera {Id} para edição", id);
                TempData["Error"] = "Erro ao carregar câmera.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Camera camera)
        {
            if (!ModelState.IsValid) return View(camera);
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Unauthorized();

                var existing = await _cameraService.GetCameraByIdAsync(camera.Id);
                if (existing == null) return NotFound();
                if (existing.UserId != user.Id && !User.IsInRole("Administrador"))
                    return Forbid();

                if (string.IsNullOrEmpty(camera.Password))
                    camera.Password = existing.Password;

                camera.UserId = existing.UserId;
                camera.CreatedAt = existing.CreatedAt;

                await _cameraService.UpdateCameraAsync(camera);
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                await _auditService.LogAsync(user?.Id ?? "", user?.FullName ?? "", "Editar Câmera", $"Câmera '{camera.Name}' editada", ip);

                TempData["Success"] = "Câmera atualizada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao editar câmera {Id}", camera.Id);
                ModelState.AddModelError(string.Empty, "Erro ao salvar alterações.");
                return View(camera);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Unauthorized();

                var camera = await _cameraService.GetCameraByIdAsync(id);
                if (camera == null) return NotFound();
                if (camera.UserId != user.Id && !User.IsInRole("Administrador"))
                    return Forbid();

                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                await _auditService.LogAsync(user.Id, user.FullName ?? "", "Excluir Câmera", $"Câmera '{camera.Name}' excluída", ip);
                await _cameraService.DeleteCameraAsync(id);

                TempData["Success"] = "Câmera excluída com sucesso.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir câmera {Id}", id);
                TempData["Error"] = "Erro ao excluir câmera.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<JsonResult> TestConnection([FromBody] TestConnectionRequest request)
        {
            try
            {
                Camera? camera;
                if (request?.Id > 0)
                {
                    camera = await _cameraService.GetCameraByIdAsync(request.Id);
                    if (camera == null)
                        return Json(new { success = false, message = "Câmera não encontrada" });
                }
                else if (request != null && !string.IsNullOrEmpty(request.IpAddress))
                {
                    camera = new Camera
                    {
                        IpAddress = request.IpAddress,
                        Port = request.Port,
                        Username = request.Username ?? "",
                        Password = request.Password ?? ""
                    };
                }
                else
                {
                    return Json(new { success = false, message = "Dados insuficientes" });
                }

                var (success, message) = await _cameraService.TestConnectionAsync(camera);
                return Json(new { success, message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao testar conexão");
                return Json(new { success = false, message = "Erro ao testar conexão." });
            }
        }
    }
}
