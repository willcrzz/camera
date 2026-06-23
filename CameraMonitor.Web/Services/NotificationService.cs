namespace CameraMonitor.Web.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public Task SendPushNotificationAsync(string userId, string title, string message)
        {
            _logger.LogInformation("Push notification não implementado: User={UserId}, Title={Title}", userId, title);
            return Task.CompletedTask;
        }

        public Task SendEmailNotificationAsync(string email, string subject, string body)
        {
            _logger.LogInformation("Email não implementado: To={Email}, Subject={Subject}", email, subject);
            return Task.CompletedTask;
        }

        public Task SendWhatsAppNotificationAsync(string phoneNumber, string message)
        {
            _logger.LogInformation("WhatsApp não implementado: To={Phone}, Message={Message}", phoneNumber, message);
            return Task.CompletedTask;
        }
    }
}
