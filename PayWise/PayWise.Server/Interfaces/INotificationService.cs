using PayWise.Server.Dtos.Notification;
using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface INotificationService
    {
        Task<Notification?> GetNotificationByIdAsync(int notificationId);
        Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(int userId);
        Task<Notification> CreateNotificationAsync(CreateNotificationDto notificationDto);
        Task MarkNotificationAsReadAsync(int notificationId);
        Task DeleteNotificationAsync(int notificationId);
    }
}