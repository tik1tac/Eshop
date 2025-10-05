using OrderService.Core.Services;

namespace OrderService.Core.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
    public StateOrder Status { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    public CreateAddressDto ShippingAddress { get; set; } = new CreateAddressDto();
}
