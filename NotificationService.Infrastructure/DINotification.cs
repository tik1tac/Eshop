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

using NotificationService.Core.Interfaces;
using NotificationService.Core.Model;
using NotificationService.Core.Services;
using NotificationService.Infrastructure.Persistance;
using NotificationService.Infrastructure.Persistance.Consumers;
using NotificationService.Infrastructure.Persistance.Repositories;

using Serilog;

namespace NotificationService.Infrastructure;

public static class DINotification
{
    public static void AddNotification(this IServiceCollection services, IConfiguration config)
    {
        Log.Logger = new LoggerConfiguration()
.MinimumLevel.Debug()
.Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
.Enrich.WithProperty("Service", "Notification.API")
.WriteTo.Console()
.CreateLogger();

        services.AddHttpClient("NotificationClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Notification"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddDbContext<NotificationContext>(options =>
    options.UseNpgsql(config.GetConnectionString("NotificationDb")));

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

                cfg.ReceiveEndpoint("notification-order-created", e =>
                {
                    e.ConfigureConsumer<OrderCreatedConsumer>(context);
                });
            });
        });
        services.AddMassTransit(x =>
        {
            x.UsingInMemory();

            x.AddRider(rider =>
            {
                rider.AddConsumer<PaymentCreatedConsumer>();

                rider.UsingKafka((context, k) =>
                {
                    k.Host("localhost:9092");

                    k.TopicEndpoint<PaymentCreated>("payment-notification", "consumer-group-payment", e =>
                    {
                        e.ConfigureConsumer<PaymentCreatedConsumer>(context);
                    });
                });
            });
        });
        services.AddScoped<INotificationService, NotificationServices>();
        services.AddScoped<INotificationTemplate, RepositoryTemplate>();
        services.AddScoped<EfMetricsInterceptor>();
        services.AddTransient<CorrelationIdHandler>();
    } 
}
