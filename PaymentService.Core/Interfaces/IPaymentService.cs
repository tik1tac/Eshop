using Auth.Core.Interfaces;

using PaymentService.Core.Model;

namespace PaymentService.Core.Interfaces;

public interface IPaymentService : IRepository<Payment>
{
    Task AddPayAsync(Payment payment);
    Task<Payment?> GetPaymentAsync(Guid id);
    Task<List<Payment>> GetUserPaymentsAsync(Guid userId);
    Task DeletePayAsync(Payment Pay);
}
