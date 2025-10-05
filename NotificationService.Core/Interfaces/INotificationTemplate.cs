using NotificationService.Core.Model;

namespace NotificationService.Core.Interfaces;

public interface INotificationTemplate:IRepository<NotificationTemplate>
{
    Task CreateNotificationTempl(NotificationTemplate templ);
    Task<NotificationTemplate?> GetNotificationTempl(Guid id);
    Task<List<NotificationTemplate>> GetAllNotificationTempl();
    Task DeleteNotificationTempl(NotificationTemplate mess);
}
