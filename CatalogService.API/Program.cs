using CatalogService.Core.Exceptions;
using CatalogService.Infrastructure;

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

builder.Services.ConfigureCatalog(builder.Configuration);

//для OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddControllers();

try
{
    Log.Information("Starting Catalog App");

    var app = builder.Build();
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddlware>();
    app.UseMiddleware<MetricsMiddleware>();
    app.UseHttpMetrics(opts =>
    {
        opts.AddCustomLabel("service", _ => "Catalog.API");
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
    Log.Fatal(exception, "Server Catalog not responding");
}
finally
{
    await Log.CloseAndFlushAsync();
}

