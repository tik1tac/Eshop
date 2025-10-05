using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderService.Core.Model;

namespace OrderService.Infrastructure.Persistance.Configuration;

public class ConfigShipAdd : IEntityTypeConfiguration<ShippingAddress>
{
    public void Configure(EntityTypeBuilder<ShippingAddress> builder)
    {
        builder.HasKey(a => a.Id);
    }
}
