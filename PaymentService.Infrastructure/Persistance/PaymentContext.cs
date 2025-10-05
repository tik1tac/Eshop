using Microsoft.EntityFrameworkCore;

using PaymentService.Core.Model;

namespace PaymentService.Infrastructure.Persistance;

public class PaymentContext : DbContext
{
    public PaymentContext(DbContextOptions<PaymentContext> options)
    : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Payment> Payment => Set<Payment>();
}
