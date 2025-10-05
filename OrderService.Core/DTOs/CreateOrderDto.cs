namespace OrderService.Core.DTOs;

public class CreateOrderDto
{
    public Guid Id { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string? IdempotencyKey { get; set; } // для защиты дублирующих запросов
}
