using System;

using PaymentService.Core.Model;

using Serilog;

namespace PaymentService.Core.Services;

public class PaymentProccess
{
    private readonly Random _random = new Random();
    public async Task<Payment> ProcessAsync(Guid orderId, decimal amount, string currency)
    {
        // Создаём объект платежа
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Amount = amount,
            Currency = currency,
            Status = PaymentStatus.Pending
        };

        // Имитируем задержку (например, общение с API)
        await Task.Delay(2000);

        // Генерируем случайный результат
        bool isSuccess = _random.Next(0, 100) > 20; // 80% успеха, 20% неудачи

        if (isSuccess)
        {
            payment.Status = PaymentStatus.Completed;
            Log.Information($"✅ Payment successful for Order {orderId}, Amount: {amount} {currency}");
        }
        else
        {
            payment.Status = PaymentStatus.Failed;
            Log.Error($"❌ Payment failed for Order {orderId}, Amount: {amount} {currency}");
        }

        return payment;
    }
}
