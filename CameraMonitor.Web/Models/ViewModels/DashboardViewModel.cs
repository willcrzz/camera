namespace CameraMonitor.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCameras { get; set; }
        public int CamerasOnline { get; set; }
        public int CamerasOffline { get; set; }
        public int ActiveAlerts { get; set; }
        public List<Event> RecentEvents { get; set; } = new();
        public List<Camera> Cameras { get; set; } = new();
    }
}
