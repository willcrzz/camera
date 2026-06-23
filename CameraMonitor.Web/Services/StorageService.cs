namespace CameraMonitor.Web.Services
{
    public class StorageService : IStorageService
    {
        private readonly string _basePath;
        private readonly long _maxStorageBytes;
        private readonly int _retentionDays;
        private readonly ILogger<StorageService> _logger;

        public StorageService(string basePath, ILogger<StorageService> logger, long maxStorageBytes = 10737418240, int retentionDays = 30)
        {
            _basePath = basePath;
            _maxStorageBytes = maxStorageBytes;
            _retentionDays = retentionDays;
            _logger = logger;
            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task<string> SaveFileAsync(byte[] data, string fileName, string folder)
        {
            try
            {
                var folderPath = Path.Combine(_basePath, folder);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);
                await File.WriteAllBytesAsync(filePath, data);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar arquivo {FileName} em {Folder}", fileName, folder);
                throw;
            }
        }

        public Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return Task.FromResult(true);
                }
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir arquivo {FilePath}", filePath);
                return Task.FromResult(false);
            }
        }

        public long GetUsedSpace()
        {
            if (!Directory.Exists(_basePath))
                return 0;
            try
            {
                return Directory.EnumerateFiles(_basePath, "*", SearchOption.AllDirectories)
                    .Sum(f =>
                    {
                        try
                        {
                            return new FileInfo(f).Length;
                        }
                        catch
                        {
                            return 0L;
                        }
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Acesso negado ao enumerar arquivos em {Path}", _basePath);
                return 0;
            }
            catch (DirectoryNotFoundException)
            {
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao calcular espaço usado em {Path}", _basePath);
                return 0;
            }
        }

        public long GetAvailableSpace()
        {
            return _maxStorageBytes - GetUsedSpace();
        }

        public int GetRetentionDays() => _retentionDays;
    }
}
