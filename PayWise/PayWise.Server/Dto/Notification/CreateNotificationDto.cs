
namespace PayWise.Server.Dtos.Notification
{
    public class CreateNotificationDto
    {
        public string NotificationMessage { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public int? NotificationTypeId { get; set; }
    }
}