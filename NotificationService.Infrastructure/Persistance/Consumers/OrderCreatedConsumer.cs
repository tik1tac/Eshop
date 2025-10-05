
using MassTransit;

using NotificationService.Core.Model;

using Serilog;

namespace NotificationService.Infrastructure.Persistance.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    public Task Consume(ConsumeContext<OrderCreated> context)
    {
        Log.Information($"Payment Succseful - {0}",context.Message.IdUser);
        return Task.CompletedTask;
    }
}
