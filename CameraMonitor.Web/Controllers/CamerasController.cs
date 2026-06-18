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

        public CamerasController(
            ICameraService cameraService,
            UserManager<ApplicationUser> userManager,
            IAuditService auditService)
        {
            _cameraService = cameraService;
            _userManager = userManager;
            _auditService = auditService;
        }

        public async Task<IActionResult> Index()
        {
            var cameras = await _cameraService.GetAllCamerasAsync();
            return View(cameras);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Camera camera)
        {
            if (!ModelState.IsValid) return View(camera);

            var user = await _userManager.GetUserAsync(User);
            camera.UserId = user?.Id ?? "";

            await _cameraService.CreateCameraAsync(camera);
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            await _auditService.LogAsync(user?.Id ?? "", user?.FullName ?? "", "Criar Câmera", $"Câmera '{camera.Name}' criada", ip);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var camera = await _cameraService.GetCameraByIdAsync(id);
            if (camera == null) return NotFound();
            return View(camera);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Camera camera)
        {
            if (!ModelState.IsValid) return View(camera);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var existing = await _cameraService.GetCameraByIdAsync(camera.Id);
            if (existing == null) return NotFound();
            if (existing.UserId != user.Id && !User.IsInRole("Administrador"))
                return Forbid();

            camera.UserId = existing.UserId;
            camera.CreatedAt = existing.CreatedAt;

            await _cameraService.UpdateCameraAsync(camera);
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            await _auditService.LogAsync(user?.Id ?? "", user?.FullName ?? "", "Editar Câmera", $"Câmera '{camera.Name}' editada", ip);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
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
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<JsonResult> TestConnection([FromBody] TestConnectionRequest request)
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
    }
}
