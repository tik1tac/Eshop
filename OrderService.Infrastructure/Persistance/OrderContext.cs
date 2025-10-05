using Microsoft.EntityFrameworkCore;

using OrderService.Core.Model;
using OrderService.Infrastructure.Persistance.Configuration;

namespace OrderService.Infrastructure.Persistance;

public class OrderContext : DbContext
{
    public OrderContext(DbContextOptions options)
: base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);
        mb.ApplyConfiguration(new ConfigOrder());
        mb.ApplyConfiguration(new ConfigOrderItem());
        mb.ApplyConfiguration(new ConfigShipAdd());
    }
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ShippingAddress> ShippingAddresses => Set<ShippingAddress>();
}
