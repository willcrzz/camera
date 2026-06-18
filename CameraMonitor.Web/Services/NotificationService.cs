namespace CameraMonitor.Web.Services
{
    public class NotificationService : INotificationService
    {
        public Task SendPushNotificationAsync(string userId, string title, string message)
        {
            return Task.CompletedTask;
        }

        public Task SendEmailNotificationAsync(string email, string subject, string body)
        {
            return Task.CompletedTask;
        }

        public Task SendWhatsAppNotificationAsync(string phoneNumber, string message)
        {
            return Task.CompletedTask;
        }
    }
}
