namespace CameraMonitor.Web.Services
{
    public interface IStorageService
    {
        Task<string> SaveFileAsync(byte[] data, string fileName, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        long GetUsedSpace();
        long GetAvailableSpace();
        int GetRetentionDays();
    }
}
