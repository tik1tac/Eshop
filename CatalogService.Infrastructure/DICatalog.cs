using System.Text;

using Auth.Core.DTOs;

using CatalogService.Core.Interfaces;
using CatalogService.Infrastructure.Persistance;
using CatalogService.Infrastructure.Persistance.Repositories;

using EShop.Shared.Logs;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using MongoDB.Driver;
using MongoDB.Driver.Core.Configuration;

using Serilog;

namespace CatalogService.Infrastructure;

public static class DICatalog
{
    public static void ConfigureCatalog(this IServiceCollection service, IConfiguration config)
    {
        //Log.Logger = new LoggerConfiguration()
        //    .MinimumLevel.Debug()
        //    .Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
        //    .Enrich.WithProperty("Service", "Catalog.API")
        //    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://elasticsearch:9200"))
        //    {
        //        AutoRegisterTemplate = true,
        //        IndexFormat = $"eshop-logs-{DateTime.UtcNow:yyyy-MM}"
        //    })
        //    .WriteTo.GrafanaLoki("http://localhost:3100")
        //    .CreateLogger();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
            .Enrich.WithProperty("Service", "Catalog.API")
            .WriteTo.Console()
            .CreateLogger();

        service.AddHttpClient("OrdersClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Orders"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        service.Configure<CatalogDatabaseSettings>(config.GetSection("CatalogDatabaseSettings"));
        service.AddSingleton<IMongoClient>(_ =>
        {
            var settings = new MongoClientSettings()
            {
                Scheme = ConnectionStringScheme.MongoDB,
                Server = new MongoServerAddress("localhost", 27017)
            };
            return new MongoClient(settings);
        });


        service.Configure<JwtSettings>(config.GetSection("JwtSettings"));
        var jwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>();

        // Настраиваем JWT Bearer
        service.AddAuthentication(options =>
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

        service.AddTransient<CorrelationIdHandler>();
        service.AddScoped<IServiceManager, ServiceManager>();
        service.AddScoped<IProductService, ProductsService>();
        service.AddScoped<ICategoriesService, CategoriesService>();
    }
}
