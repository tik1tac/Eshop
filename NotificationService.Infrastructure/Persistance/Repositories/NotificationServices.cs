
using Auth.Infrastructure.Persistence.Repository;

using NotificationService.Core.Interfaces;
using NotificationService.Core.Model;

namespace NotificationService.Infrastructure.Persistance.Repositories;

public class NotificationServices : RepositoryBase<NotificationMessage>, INotificationService
{
    public NotificationServices(NotificationContext context) : base(context)
    {
    }

    public async Task CreateNotification(NotificationMessage mess) => await AddAsync(mess);

    public async Task DeleteNotification(NotificationMessage mess) => await DeleteAsync(mess);

    public async Task<List<NotificationMessage>> GetAllNotification() => await GetAllAsync();

    public async Task<NotificationMessage?> GetNotification(Guid id) => (await GetByConditionAsync(p => p.Id.Equals(id))).FirstOrDefault();
}
