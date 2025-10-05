using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderService.Core.Model;

namespace OrderService.Infrastructure.Persistance.Configuration;

public class ConfigOrder : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Total).HasColumnType("decimal(18,2)");
        builder.HasOne(o => o.ShippingAddress).WithOne(a => a.Order).HasForeignKey<ShippingAddress>(a => a.OrderId);
        builder.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
