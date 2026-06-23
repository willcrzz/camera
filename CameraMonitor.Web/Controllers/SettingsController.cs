using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditService _auditService;
        private readonly ILogger<SettingsController> _logger;

        public SettingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IAuditService auditService,
            ILogger<SettingsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _auditService = auditService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var configs = await _context.SystemConfigs.ToListAsync();
                return View(configs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar configurações");
                TempData["Error"] = "Erro ao carregar configurações.";
                return View(new List<SystemConfig>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string key, string value)
        {
            try
            {
                var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == key);
                if (config == null)
                {
                    config = new SystemConfig { Key = key, Value = value };
                    _context.SystemConfigs.Add(config);
                }
                else
                {
                    config.Value = value;
                }

                await _context.SaveChangesAsync();

                var user = await _userManager.GetUserAsync(User);
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                await _auditService.LogAsync(user?.Id ?? "", user?.FullName ?? "", "Configuração", $"Config '{key}' alterada para '{value}'", ip);

                TempData["Success"] = "Configuração salva com sucesso.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar configuração {Key}", key);
                TempData["Error"] = "Erro ao salvar configuração.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
