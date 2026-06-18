using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public interface IAuditService
    {
        Task LogAsync(string userId, string userName, string action, string details, string ipAddress);
        Task<List<AuditLog>> GetRecentLogsAsync(int count = 50);
    }
}
