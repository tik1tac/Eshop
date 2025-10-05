using Auth.Infrastructure;

using CatalogService.Core.Exceptions;

using EShop.Shared.Logs;
using EShop.Shared.Metrics;

using Prometheus;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .Enrich.FromLogContext()
        .WriteTo.Console(); // stdout, потом подхватит Promtail
});

builder.Services.AddAuth(builder.Configuration);

//для OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddControllers();

try
{
    var app = builder.Build();
    Log.Information("Starting Auth App");

    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddlware>();
    app.UseMiddleware<MetricsMiddleware>();
    app.UseHttpMetrics(opts =>
    {
        opts.AddCustomLabel("service", _ => "Auth.API");
    });

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.UseHttpMetrics();
    app.MapMetrics();

    await app.RunAsync();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Server Auth not responding");
}
finally
{
    await Log.CloseAndFlushAsync();
}