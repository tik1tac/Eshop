

using Auth.Infrastructure.Persistence.Repository;

using OrderService.Core.Interfaces;
using OrderService.Core.Model;
using OrderService.Core.Services;

namespace OrderService.Infrastructure.Persistance.Repositories;

public class OrderServ : RepositoryBase<Order>, IOrderService
{
    public OrderServ(OrderContext context) : base(context)
    {
    }

    public async Task CancelOrderAsync(Order order) => await DeleteAsync(order);

    public async Task CreateOrderAsync(Order dto) => await AddAsync(dto);

    public async Task<Order?> GetOrderAsync(Guid id) => (await GetByConditionAsync(p => p.Id.Equals(id))).FirstOrDefault();

    public async Task<List<Order>> GetUserOrdersAsync(Guid userId) => await GetAllAsync();

    public async Task UpdateStatusAsync(Guid id, StateOrder status)
    {
        var order = await GetOrderAsync(id);
        order.Status = status;
        await UpdateAsync(order);
    }

}
