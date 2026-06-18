namespace CameraMonitor.Web.Models
{
    public class TestConnectionRequest
    {
        public int Id { get; set; }
        public string? IpAddress { get; set; }
        public int Port { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
