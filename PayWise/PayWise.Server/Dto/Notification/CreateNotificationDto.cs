
using PayWise.Server.Models;

namespace PayWise.Server.Dtos.Notification
{
    public class CreateNotificationDto
    {
        public string NotificationMessage { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public NotificationType NotificationType { get; set; }
    }
}