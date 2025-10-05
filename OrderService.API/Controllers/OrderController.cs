using Mapster;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using OrderService.Core.DTOs;
using OrderService.Core.Interfaces;
using OrderService.Core.Model;
using OrderService.Core.Services.Publisher;

namespace OrderService.API.Controllers
{
    [ApiController]
    [Route("order")]
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly OrderCreatedPublisher publisher;
        public OrderController(IOrderService orderService, OrderCreatedPublisher _publisher)
        {
            _orderService = orderService;
            publisher = _publisher;
        }

        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet("id")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var order = await _orderService.GetOrderAsync(id);
            if (order is null) return NotFound("Order Not Found");

            return Ok(order);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto order)
        {
            await _orderService.CreateOrderAsync(order.Adapt<Order>());
            decimal TotalAmount = 0;
            foreach (var item in order.Items)
            {
                TotalAmount += item.UnitPrice * item.Quantity;
            }
            await publisher.OrderPublish(order.Id, TotalAmount);

            return Ok();
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var userId = User.FindFirst("sub")?.Value ?? throw new UnauthorizedAccessException();
            var orders = await _orderService.GetUserOrdersAsync(Guid.Parse(userId));
            if (orders is null) return NotFound("Orders Not Found");

            return Ok(orders);
        }
        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpDelete("id")]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            var order = await _orderService.GetOrderAsync(id);
            if (order is null) return NotFound("Order Not Found");

            await _orderService.DeleteAsync(order);
            return Ok();
        }
    }
}
