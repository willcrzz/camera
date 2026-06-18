using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public interface ICameraService
    {
        Task<List<Camera>> GetAllCamerasAsync();
        Task<List<Camera>> GetCamerasByUserAsync(string userId);
        Task<Camera?> GetCameraByIdAsync(int id);
        Task<Camera> CreateCameraAsync(Camera camera);
        Task<Camera> UpdateCameraAsync(Camera camera);
        Task DeleteCameraAsync(int id);
        Task<(bool Success, string Message)> TestConnectionAsync(Camera camera);
        Task<int> GetOnlineCountAsync();
        Task<int> GetOfflineCountAsync();
        Task<int> GetTotalCountAsync();
    }
}
