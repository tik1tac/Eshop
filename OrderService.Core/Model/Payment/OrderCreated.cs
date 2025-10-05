namespace OrderService.Core.Model.Payment;

internal class OrderCreated
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
}
