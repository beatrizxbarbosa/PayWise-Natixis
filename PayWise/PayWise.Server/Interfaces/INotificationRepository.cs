using PayWise.Server.Models;

namespace PayWise.Server.Interfaces
{
    public interface INotificationRepository
    {
        Task<Notification?> GetByIdAsync(int notificationId);
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<IEnumerable<Notification>> GetByUserIdAsync(int userId);
        Task AddAsync(Notification notification);
        void Update(Notification notification);
        void Delete(Notification notification);
    }
}