namespace PaymentService.Core.Interfaces;

public interface IRepositoryWrapper
{
    IPaymentService Payment {  get; }
    Task SaveChangesAsync();
}
