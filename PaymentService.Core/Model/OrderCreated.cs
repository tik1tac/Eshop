namespace PaymentService.Core.Model;

public class OrderCreated
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
}
