using OrderService.Core.Services;

namespace OrderService.Core.Model;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = null!; // from JWT sub
    public StateOrder Status { get; set; } = StateOrder.Created;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ShippingAddress ShippingAddress { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
