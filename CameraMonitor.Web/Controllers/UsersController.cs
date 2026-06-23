using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Models;
using CameraMonitor.Web.Models.ViewModels;
using CameraMonitor.Web.Services;

namespace CameraMonitor.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditService _auditService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(UserManager<ApplicationUser> userManager, IAuditService auditService, ILogger<UsersController> logger)
        {
            _userManager = userManager;
            _auditService = auditService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var users = await _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
                return View(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar usuários");
                TempData["Error"] = "Erro ao carregar usuários.";
                return View(new List<ApplicationUser>());
            }
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    Profile = model.Profile,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.Profile);
                    var currentUser = await _userManager.GetUserAsync(User);
                    var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    await _auditService.LogAsync(currentUser?.Id ?? "", currentUser?.FullName ?? "", "Criar Usuário", $"Usuário '{user.FullName}' criado", ip);
                    TempData["Success"] = "Usuário criado com sucesso.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar usuário");
                ModelState.AddModelError(string.Empty, "Erro ao criar usuário.");
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuário {Id}", id);
                TempData["Error"] = "Erro ao carregar usuário.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ApplicationUser model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null) return NotFound();

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.UserName = model.Email;
                user.Profile = model.Profile;
                user.IsActive = model.IsActive;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    var currentUser = await _userManager.GetUserAsync(User);
                    var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    await _auditService.LogAsync(currentUser?.Id ?? "", currentUser?.FullName ?? "", "Editar Usuário", $"Usuário '{user.FullName}' editado", ip);
                    TempData["Success"] = "Usuário atualizado com sucesso.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao editar usuário {Id}", model.Id);
                ModelState.AddModelError(string.Empty, "Erro ao salvar alterações.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                    var currentUser = await _userManager.GetUserAsync(User);
                    var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    await _auditService.LogAsync(currentUser?.Id ?? "", currentUser?.FullName ?? "", "Excluir Usuário", $"Usuário '{user.FullName}' excluído", ip);
                    TempData["Success"] = "Usuário excluído com sucesso.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir usuário {Id}", id);
                TempData["Error"] = "Erro ao excluir usuário.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleBlock(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    user.IsActive = !user.IsActive;
                    if (!user.IsActive)
                    {
                        await _userManager.SetLockoutEnabledAsync(user, true);
                        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                    }
                    else
                    {
                        await _userManager.SetLockoutEnabledAsync(user, false);
                        await _userManager.SetLockoutEndDateAsync(user, null);
                    }

                    await _userManager.UpdateAsync(user);
                    TempData["Success"] = $"Usuário {(user.IsActive ? "ativado" : "bloqueado")} com sucesso.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao alternar bloqueio do usuário {Id}", id);
                TempData["Error"] = "Erro ao alterar status do usuário.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
