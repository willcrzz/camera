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

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Events()
        {
            var events = await _context.Events
                .Include(e => e.Camera)
                .OrderByDescending(e => e.Timestamp)
                .ToListAsync();

            ViewBag.TotalEvents = events.Count;
            ViewBag.EventsByCamera = events.GroupBy(e => e.Camera?.Name ?? "Sem câmera")
                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.EventsByType = events.GroupBy(e => e.EventType)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(events);
        }

        public async Task<IActionResult> Usage()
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
    }
}
