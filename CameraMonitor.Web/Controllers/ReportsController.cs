using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;

namespace CameraMonitor.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(ApplicationDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Events()
        {
            try
            {
                var totalEvents = await _context.Events.CountAsync();

                var eventsByCamera = await _context.Events
                    .GroupBy(e => e.Camera != null ? e.Camera.Name : "Sem câmera")
                    .Select(g => new { Camera = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Camera, g => g.Count);

                var eventsByType = await _context.Events
                    .GroupBy(e => e.EventType)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Type, g => g.Count);

                var events = await _context.Events
                    .Include(e => e.Camera)
                    .OrderByDescending(e => e.Timestamp)
                    .Take(1000)
                    .ToListAsync();

                ViewBag.TotalEvents = totalEvents;
                ViewBag.EventsByCamera = eventsByCamera;
                ViewBag.EventsByType = eventsByType;

                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar relatório de eventos");
                TempData["Error"] = "Erro ao gerar relatório.";
                return View(new List<CameraMonitor.Web.Models.Event>());
            }
        }

        public async Task<IActionResult> Usage()
        {
            try
            {
                var totalUsers = await _context.Users.CountAsync();
                var totalCameras = await _context.Cameras.CountAsync();
                var totalEvents = await _context.Events.CountAsync();
                var totalCaptures = await _context.Captures.CountAsync();
                var totalRecordings = await _context.Recordings.CountAsync();

                ViewBag.TotalUsers = totalUsers;
                ViewBag.TotalCameras = totalCameras;
                ViewBag.TotalEvents = totalEvents;
                ViewBag.TotalCaptures = totalCaptures;
                ViewBag.TotalRecordings = totalRecordings;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar relatório de uso");
                TempData["Error"] = "Erro ao gerar relatório.";
                return View();
            }
        }
    }
}
