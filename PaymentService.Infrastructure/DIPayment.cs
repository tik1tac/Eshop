using System.Text;

using Auth.Core.DTOs;

using EShop.Shared.Logs;
using EShop.Shared.Metrics;

using MassTransit;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using PaymentService.Core.Interfaces;
using PaymentService.Core.Model;
using PaymentService.Core.Services;
using PaymentService.Infrastructure.Persistance;
using PaymentService.Infrastructure.Persistance.Consumers;
using PaymentService.Infrastructure.Persistance.Reopositories;

using Serilog;

namespace PaymentService.Infrastructure;

public static class DIPayment
{
    public static void AddPayment(this IServiceCollection services, IConfiguration config)
    {
        Log.Logger = new LoggerConfiguration()
.MinimumLevel.Debug()
.Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
.Enrich.WithProperty("Service", "Payment.API")
.WriteTo.Console()
.CreateLogger();

        services.AddHttpClient("PaymentClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Payment"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddDbContext<PaymentContext>(options =>
            options.UseNpgsql(config.GetConnectionString("PaymentDb")));

        services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
        var jwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>();

        // Настраиваем JWT Bearer
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.Secret))
            };
        });

        services.AddMassTransit(x =>
        {
            x.AddConsumer<OrderCreatedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("rabbitmq://localhost", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                cfg.ReceiveEndpoint("payment-order-created", e =>
                {
                    e.ConfigureConsumer<OrderCreatedConsumer>(context);
                });
            });
        });
        services.AddMassTransit(x =>
        {
            x.UsingInMemory();
            // Rider = транспорт для Kafka
            x.AddRider(rider =>
            {
                rider.AddProducer<PaymentCreated>("payment-notification");
                rider.UsingKafka((context, k) =>
                {
                    k.Host("localhost:9092"); // Адрес Kafka брокера
                });
            });
        });
        services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
        services.AddScoped<IPaymentService, PaymentServices>();
        services.AddScoped<EfMetricsInterceptor>();
        services.AddTransient<CorrelationIdHandler>();
        services.AddScoped<PaymentProccess>();
    }
}
