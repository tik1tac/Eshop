using MassTransit;

using NotificationService.Core.Model;

using Serilog;

namespace NotificationService.Infrastructure.Persistance.Consumers;

public class PaymentCreatedConsumer : IConsumer<PaymentCreated>
{
    public Task Consume(ConsumeContext<PaymentCreated> context)
    {

        Log.Information("Immitation sent sms, telegram and mail");
        return Task.CompletedTask;
    }
}
