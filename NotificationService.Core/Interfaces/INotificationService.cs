using NotificationService.Core.Model;

namespace NotificationService.Core.Interfaces;

public interface INotificationService : IRepository<NotificationMessage>
{
    Task CreateNotification(NotificationMessage mess);
    Task<NotificationMessage?> GetNotification(Guid id);
    Task<List<NotificationMessage>> GetAllNotification();
    Task DeleteNotification(NotificationMessage mess);
}
