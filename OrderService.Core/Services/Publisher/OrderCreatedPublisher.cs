using MassTransit;

using OrderService.Core.Model.Payment;

namespace OrderService.Core.Services.Publisher
{
    public class OrderCreatedPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;
        public OrderCreatedPublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task OrderPublish(Guid id, decimal Amount)
        {
            await _publishEndpoint.Publish(new OrderCreated
            {
                Id = id,
                Amount = Amount
            });
        }
    }
}
