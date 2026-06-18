using Microsoft.AspNetCore.SignalR;

namespace CameraMonitor.Web.Hubs
{
    public class MonitoringHub : Hub
    {
        public async Task JoinCameraGroup(int cameraId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"camera-{cameraId}");
        }

        public async Task LeaveCameraGroup(int cameraId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"camera-{cameraId}");
        }

        public async Task SendCameraStatus(int cameraId, bool isOnline)
        {
            await Clients.Group($"camera-{cameraId}").SendAsync("CameraStatusChanged", cameraId, isOnline);
        }

        public async Task SendAlert(string message)
        {
            await Clients.All.SendAsync("ReceiveAlert", message);
        }
    }
}
