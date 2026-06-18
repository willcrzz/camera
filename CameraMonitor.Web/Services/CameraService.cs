using Microsoft.EntityFrameworkCore;
using CameraMonitor.Web.Data;
using CameraMonitor.Web.Models;

namespace CameraMonitor.Web.Services
{
    public class CameraService : ICameraService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICryptoService _cryptoService;

        public CameraService(ApplicationDbContext context, ICryptoService cryptoService)
        {
            _context = context;
            _cryptoService = cryptoService;
        }

        public async Task<List<Camera>> GetAllCamerasAsync()
        {
            var cameras = await _context.Cameras.OrderByDescending(c => c.CreatedAt).ToListAsync();
            foreach (var camera in cameras)
                DecryptCameraPassword(camera);
            return cameras;
        }

        public async Task<List<Camera>> GetCamerasByUserAsync(string userId)
        {
            var cameras = await _context.Cameras
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            foreach (var camera in cameras)
                DecryptCameraPassword(camera);
            return cameras;
        }

        public async Task<Camera?> GetCameraByIdAsync(int id)
        {
            var camera = await _context.Cameras.FindAsync(id);
            if (camera != null)
                DecryptCameraPassword(camera);
            return camera;
        }

        public async Task<Camera> CreateCameraAsync(Camera camera)
        {
            camera.CreatedAt = DateTime.UtcNow;
            camera.Status = "Offline";
            if (!string.IsNullOrEmpty(camera.Password))
                camera.Password = _cryptoService.Encrypt(camera.Password);
            _context.Cameras.Add(camera);
            await _context.SaveChangesAsync();
            return camera;
        }

        public async Task<Camera> UpdateCameraAsync(Camera camera)
        {
            if (!string.IsNullOrEmpty(camera.Password))
                camera.Password = _cryptoService.Encrypt(camera.Password);
            _context.Cameras.Update(camera);
            await _context.SaveChangesAsync();
            return camera;
        }

        private void DecryptCameraPassword(Camera camera)
        {
            if (!string.IsNullOrEmpty(camera.Password))
                camera.Password = _cryptoService.Decrypt(camera.Password);
        }

        public async Task DeleteCameraAsync(int id)
        {
            var camera = await _context.Cameras.FindAsync(id);
            if (camera != null)
            {
                _context.Cameras.Remove(camera);
                await _context.SaveChangesAsync();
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
