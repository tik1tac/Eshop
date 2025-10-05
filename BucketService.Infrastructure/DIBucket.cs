using System.Text;

using Auth.Core.DTOs;

using BucketService.Core.Interfaces;
using BucketService.Core.Services;
using BucketService.Core.Services.Grpc;
using BucketService.Infrastructure.Persistance.Repositories;

using BusketOrder.Grpc;

using EShop.Shared.Logs;

using MassTransit;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using Serilog;

namespace BucketService.Infrastructure;

public static class DIBucket
{
    public static void AddBucket(this IServiceCollection services, IConfiguration config)
    {
        Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
    .Enrich.WithProperty("Service", "Busket.API")
    .WriteTo.Console()
    .CreateLogger();

        services.AddHttpClient("BusketClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Busket"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = config.GetConnectionString("RedisConn");
            options.InstanceName = "BusketService";
        });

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

        services.AddGrpc();
        services.AddScoped<OrderGrpcService>();
        services.AddScoped<ICasheService, CasheService>();
        services.AddTransient<CorrelationIdHandler>();
    }
}
