namespace CameraMonitor.Web.Services
{
    public interface INotificationService
    {
        Task SendPushNotificationAsync(string userId, string title, string message);
        Task SendEmailNotificationAsync(string email, string subject, string body);
        Task SendWhatsAppNotificationAsync(string phoneNumber, string message);
    }
}
