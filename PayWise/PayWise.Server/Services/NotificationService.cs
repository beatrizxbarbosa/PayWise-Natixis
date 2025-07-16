using PayWise.Server.Dtos.Notification;
using PayWise.Server.Models;
using PayWise.Server.Interfaces;
using PayWise.Server.Repositories;

namespace PayWise.Server.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly PayWiseContext _context;

        public NotificationService(INotificationRepository notificationRepository, PayWiseContext context)
        {
            _notificationRepository = notificationRepository;
            _context = context;
        }

        public async Task<Notification?> GetNotificationByIdAsync(int notificationId)
        {
            return await _notificationRepository.GetByIdAsync(notificationId);
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(int userId)
        {
            return await _notificationRepository.GetByUserIdAsync(userId);
        }

        public async Task<Notification> CreateNotificationAsync(CreateNotificationDto notificationDto)
        {
            if (string.IsNullOrWhiteSpace(notificationDto.NotificationMessage))
            {
                throw new ArgumentException("A mensagem da notificação não pode ser vazia.");
            }

            var notification = new Notification
            {
                NotificationMessage = notificationDto.NotificationMessage,
                UserId = notificationDto.UserId,
                NotificationType = notificationDto.NotificationType,
                // Lógica de Negócio: Definir valores padrão ao criar
                NotificationDate = DateOnly.FromDateTime(DateTime.UtcNow),
                NotificationStatus = false // false = não lida
            };

            await _notificationRepository.AddAsync(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        public async Task MarkNotificationAsReadAsync(int notificationId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification == null)
            {
                throw new KeyNotFoundException("Notificação não encontrada.");
            }

            // Lógica de Negócio: Apenas altera o status
            notification.NotificationStatus = true;

            _notificationRepository.Update(notification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNotificationAsync(int notificationId)
        {
            var notificationToDelete = await _notificationRepository.GetByIdAsync(notificationId);
            if (notificationToDelete != null)
            {
                _notificationRepository.Delete(notificationToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}