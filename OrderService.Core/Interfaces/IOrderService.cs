using Auth.Core.Interfaces;

using OrderService.Core.Model;
using OrderService.Core.Services;

namespace OrderService.Core.Interfaces;

public interface IOrderService : IRepository<Order>
{
    Task CreateOrderAsync(Order dto);
    Task<Order?> GetOrderAsync(Guid id);
    Task<List<Order>> GetUserOrdersAsync(Guid userId);
    Task CancelOrderAsync(Order order);
    Task UpdateStatusAsync(Guid id, StateOrder status);
}
