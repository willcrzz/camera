using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public interface IRecordingsService
    {
        Task<List<Recording>> GetAllRecordingsAsync();
        Task<Recording?> GetRecordingByIdAsync(int id);
        Task<Recording> CreateRecordingAsync(Recording recording);
        Task DeleteRecordingAsync(int id);
    }
}
