
using Auth.Infrastructure.Persistence.Repository;

using PaymentService.Core.Interfaces;
using PaymentService.Core.Model;

namespace PaymentService.Infrastructure.Persistance.Reopositories;

public class PaymentServices : RepositoryBase<Payment>, IPaymentService
{
    public PaymentServices(PaymentContext context) : base(context)
    {
    }

    public async Task AddPayAsync(Payment payment)=> await AddAsync(payment);

    public async Task DeletePayAsync(Payment Pay)=> await DeleteAsync(Pay);

    public async Task<Payment?> GetPaymentAsync(Guid id) => (await GetByConditionAsync(p=>p.Id.Equals(id))).FirstOrDefault();

    public async Task<List<Payment>> GetUserPaymentsAsync(Guid userId)=> await GetAllAsync();
}
