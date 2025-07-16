// 📁 Repositories/NotificationRepository.cs

using Microsoft.EntityFrameworkCore;
using PayWise.Server.Models;
using PayWise.Server.Interfaces;

namespace PayWise.Server.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly PayWiseContext _context;

        public NotificationRepository(PayWiseContext context)
        {
            _context = context;
        }

        public async Task<Notification?> GetByIdAsync(int notificationId)
        {
            return await _context.Notifications.FindAsync(notificationId);
        }

        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _context.Notifications.ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId)
        {
            // Retorna notificações para um utilizador específico, ordenadas pela mais recente
            return await _context.Notifications
                                 .Where(n => n.UserId == userId)
                                 .OrderByDescending(n => n.NotificationDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
        }

        public void Update(Notification notification)
        {
            _context.Notifications.Update(notification);
        }

        public void Delete(Notification notification)
        {
            _context.Notifications.Remove(notification);
        }
    }
}