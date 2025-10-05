
using PaymentService.Core.Interfaces;

namespace PaymentService.Infrastructure.Persistance.Reopositories;

public class RepositoryWrapper : IRepositoryWrapper
{
    private readonly PaymentContext _context;
    public RepositoryWrapper(PaymentContext context)
    {
        _context = context;
    }
    private IPaymentService _pay;
    public IPaymentService Payment => _pay ?? new PaymentServices(_context);

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}
