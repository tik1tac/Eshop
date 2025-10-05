namespace OrderService.Core.Services;

public enum StateOrder
{
    Created = 0,
    PendingPayment = 10,
    Paid = 20,
    Cancelled = 30,
    Shipped = 40,
    Completed = 50,
    Failed = 60
}
