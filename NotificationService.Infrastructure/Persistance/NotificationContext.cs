using Microsoft.EntityFrameworkCore;

using NotificationService.Core.Model;

namespace NotificationService.Infrastructure.Persistance;

public class NotificationContext : DbContext
{
    public NotificationContext(DbContextOptions<NotificationContext> options)
: base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<NotificationMessage> NotMess => Set<NotificationMessage>();
    public DbSet<NotificationTemplate> NotTemp => Set<NotificationTemplate>();
}
