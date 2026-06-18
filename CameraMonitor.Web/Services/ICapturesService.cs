using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public interface ICapturesService
    {
        Task<List<Capture>> GetAllCapturesAsync();
        Task<Capture?> GetCaptureByIdAsync(int id);
        Task<Capture> CreateCaptureAsync(Capture capture);
        Task DeleteCaptureAsync(int id);
    }
}
