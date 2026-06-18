namespace CameraMonitor.Web.Services
{
    public class StorageService : IStorageService
    {
        private readonly string _basePath;
        private readonly long _maxStorageBytes;
        private readonly int _retentionDays;

        public StorageService(string basePath, long maxStorageBytes = 10737418240, int retentionDays = 30)
        {
            _basePath = basePath;
            _maxStorageBytes = maxStorageBytes;
            _retentionDays = retentionDays;
            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task<string> SaveFileAsync(byte[] data, string fileName, string folder)
        {
            var folderPath = Path.Combine(_basePath, folder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);
            await File.WriteAllBytesAsync(filePath, data);
            return filePath;
        }

        public Task<bool> DeleteFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public long GetUsedSpace()
        {
            if (!Directory.Exists(_basePath))
                return 0;
            return new DirectoryInfo(_basePath)
                .GetFiles("*", SearchOption.AllDirectories)
                .Sum(f => f.Length);
        }

        public long GetAvailableSpace()
        {
            return _maxStorageBytes - GetUsedSpace();
        }

        public int GetRetentionDays() => _retentionDays;
    }
}
