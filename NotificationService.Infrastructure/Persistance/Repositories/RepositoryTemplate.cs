
using Auth.Infrastructure.Persistence.Repository;

using NotificationService.Core.Interfaces;
using NotificationService.Core.Model;

namespace NotificationService.Infrastructure.Persistance.Repositories;

public class RepositoryTemplate : RepositoryBase<NotificationTemplate>, INotificationTemplate
{
    public RepositoryTemplate(NotificationContext context) : base(context)
    {
    }

    public async Task CreateNotificationTempl(NotificationTemplate templ)=> await AddAsync(templ);

    public async Task DeleteNotificationTempl(NotificationTemplate mess)=> await DeleteAsync(mess);

    public async Task<List<NotificationTemplate>> GetAllNotificationTempl()=> await GetAllAsync();

    public async Task<NotificationTemplate?> GetNotificationTempl(Guid id)=> (await GetByConditionAsync(p=>p.Id.Equals(id))).FirstOrDefault();
}
