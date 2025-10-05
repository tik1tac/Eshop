using MassTransit;

using PaymentService.Core.Interfaces;
using PaymentService.Core.Model;
using PaymentService.Core.Services;

namespace PaymentService.Infrastructure.Persistance.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly IPaymentService service;
    private readonly IPublishEndpoint publish;
    public OrderCreatedConsumer(IPaymentService context, IPublishEndpoint _publish)
    {
        this.service = context;
        this.publish = _publish;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var pay = new Payment
        {
            OrderId = context.Message.Id,
            Amount = context.Message.Amount,
            Status = PaymentStatus.Pending
        };
        await service.AddAsync(pay);

        await publish.Publish(new PaymentCreated
        {
            IdOrder = pay.OrderId
        });
        
    }

}
