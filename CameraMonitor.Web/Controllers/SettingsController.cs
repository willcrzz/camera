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

        public SettingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IAuditService auditService)
        {
            _context = context;
            _userManager = userManager;
            _auditService = auditService;
        }

        public async Task<IActionResult> Index()
        {
            var configs = await _context.SystemConfigs.ToListAsync();
            return View(configs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string key, string value)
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

            return RedirectToAction(nameof(Index));
        }
    }
}
