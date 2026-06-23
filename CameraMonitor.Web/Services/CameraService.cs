using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class CameraService : ICameraService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICryptoService _cryptoService;
        private readonly ILogger<CameraService> _logger;

        public CameraService(ApplicationDbContext context, ICryptoService cryptoService, ILogger<CameraService> logger)
        {
            _context = context;
            _cryptoService = cryptoService;
            _logger = logger;
        }

        public async Task<List<Camera>> GetAllCamerasAsync()
        {
            try
            {
                var cameras = await _context.Cameras.OrderByDescending(c => c.CreatedAt).ToListAsync();
                foreach (var camera in cameras)
                    DecryptCameraPassword(camera);
                return cameras;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar câmeras");
                return new List<Camera>();
            }
        }

        public async Task<List<Camera>> GetCamerasByUserAsync(string userId)
        {
            try
            {
                var cameras = await _context.Cameras
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();
                foreach (var camera in cameras)
                    DecryptCameraPassword(camera);
                return cameras;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar câmeras do usuário {UserId}", userId);
                return new List<Camera>();
            }
        }

        public async Task<Camera?> GetCameraByIdAsync(int id)
        {
            try
            {
                var camera = await _context.Cameras.FindAsync(id);
                if (camera != null)
                    DecryptCameraPassword(camera);
                return camera;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar câmera {Id}", id);
                return null;
            }
        }

        public async Task<Camera> CreateCameraAsync(Camera camera)
        {
            try
            {
                camera.CreatedAt = DateTime.UtcNow;
                camera.Status = "Offline";
                if (!string.IsNullOrEmpty(camera.Password))
                    camera.Password = _cryptoService.Encrypt(camera.Password);
                _context.Cameras.Add(camera);
                await _context.SaveChangesAsync();
                return camera;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar câmera {Name}", camera.Name);
                throw;
            }
        }

        public async Task<Camera> UpdateCameraAsync(Camera camera)
        {
            try
            {
                if (!string.IsNullOrEmpty(camera.Password))
                {
                    var existing = await _context.Cameras.AsNoTrackingWithIdentityResolution().FirstOrDefaultAsync(c => c.Id == camera.Id);
                    if (existing != null && camera.Password == _cryptoService.Decrypt(existing.Password))
                    {
                        camera.Password = existing.Password;
                    }
                    else
                    {
                        camera.Password = _cryptoService.Encrypt(camera.Password);
                    }
                }
                _context.Cameras.Update(camera);
                await _context.SaveChangesAsync();
                return camera;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar câmera {Id}", camera.Id);
                throw;
            }
        }

        private void DecryptCameraPassword(Camera camera)
        {
            if (!string.IsNullOrEmpty(camera.Password))
                camera.Password = _cryptoService.Decrypt(camera.Password);
        }

        public async Task DeleteCameraAsync(int id)
        {
            try
            {
                var camera = await _context.Cameras.FindAsync(id);
                if (camera != null)
                {
                    _context.Cameras.Remove(camera);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir câmera {Id}", id);
                throw;
            }
        }

        public Task<(bool Success, string Message)> TestConnectionAsync(Camera camera)
        {
            try
            {
                using var tcpClient = new System.Net.Sockets.TcpClient();
                var result = tcpClient.BeginConnect(camera.IpAddress, camera.Port, null, null);
                var success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5));
                if (success)
                {
                    tcpClient.EndConnect(result);
                    return Task.FromResult((true, "Conectado"));
                }
                return Task.FromResult((false, "Câmera indisponível"));
            }
            catch (UriFormatException)
            {
                return Task.FromResult((false, "Endereço inválido"));
            }
            catch (System.Net.Sockets.SocketException)
            {
                return Task.FromResult((false, "Câmera indisponível"));
            }
            catch (InvalidOperationException)
            {
                return Task.FromResult((false, "Falha de autenticação"));
            }
            catch (Exception ex)
            {
                return Task.FromResult((false, $"Erro inesperado: {ex.Message}"));
            }
        }

        public async Task<int> GetOnlineCountAsync()
        {
            return await _context.Cameras.CountAsync(c => c.IsOnline);
        }

        public async Task<int> GetOfflineCountAsync()
        {
            return await _context.Cameras.CountAsync(c => !c.IsOnline);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Cameras.CountAsync();
        }
    }
}
