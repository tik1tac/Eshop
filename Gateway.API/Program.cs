using System.Text;

using Auth.Core.DTOs;

using CatalogService.Core.Exceptions;

using Confluent.Kafka;

using EShop.Shared.Logs;
using EShop.Shared.Metrics;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using Ocelot.Cache.CacheManager;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Values;

using Prometheus;

using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .Enrich.FromLogContext()
        .WriteTo.Console(); // stdout, потом подхватит Promtail
});
Log.Logger = new LoggerConfiguration()
.MinimumLevel.Debug()
.Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
.Enrich.WithProperty("Service", "Gateway.API")
.WriteTo.Console()
.CreateLogger();

builder.Services.AddHttpClient("PaymentClient", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Services:Gateway"]!);
}).AddHttpMessageHandler<CorrelationIdHandler>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

// Настраиваем JWT Bearer
builder.Services.AddAuthentication(options =>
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

builder.Services.AddOcelot(builder.Configuration)
    .AddCacheManager(x =>
    {
        x.WithDictionaryHandle();
    });
builder.Configuration.AddJsonFile("ocelot.json", false, false);

try
{
    var app = builder.Build();
    Log.Information("Starting Gateway App");
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddlware>();
    app.UseMiddleware<MetricsMiddleware>();
    app.UseHttpMetrics(opts =>
    {
        opts.AddCustomLabel("service", _ => "Gateway.API");
    });

    app.UseAuthentication();
    app.UseAuthorization();
    await app.UseOcelot();
    app.UseHttpMetrics();
    app.MapMetrics();
    await app.RunAsync();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Server Gateway not responding");
}
finally
{
    await Log.CloseAndFlushAsync();
}


