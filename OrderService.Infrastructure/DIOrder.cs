using System.Text;

using Auth.Core.DTOs;

using AuthOrder.Grpc;

using BusketOrder.Grpc;

using EShop.Shared.Logs;
using EShop.Shared.Metrics;

using MassTransit;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using OrderService.Core.Interfaces;
using OrderService.Core.Services.Grpc;
using OrderService.Core.Services.Publisher;
using OrderService.Infrastructure.Persistance;
using OrderService.Infrastructure.Persistance.Repositories;

using Serilog;

namespace OrderService.Infrastructure;

public static class DIOrder
{
    public static void AddOrder(this IServiceCollection services, IConfiguration config)
    {
        Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
    .Enrich.WithProperty("Service", "Order.API")
    .WriteTo.Console()
    .CreateLogger();

        services.AddHttpClient("OrderClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Order"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddDbContext<OrderContext>(options =>
            options.UseNpgsql(config.GetConnectionString("OrderDb")));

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

        services.AddGrpcClient<BusketServices.BusketServicesClient>(o =>
        {
            o.Address = new Uri("http://localhost:5240");
        });
        services.AddGrpcClient<AuthOrderService.AuthOrderServiceClient>(o =>
        {
            o.Address = new Uri("http://localhost:5101");
        });

        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq();
        });

        services.AddScoped<OrderCreatedPublisher>();
        services.AddScoped<BusketGrpcClient>();
        services.AddGrpc();
        services.AddScoped<BusketGrpcClient>();
        services.AddScoped<IOrderService, OrderServ>();
        services.AddTransient<CorrelationIdHandler>();
        services.AddScoped<EfMetricsInterceptor>();
    }
}
