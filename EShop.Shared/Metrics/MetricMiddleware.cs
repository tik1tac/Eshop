using System.Diagnostics;

using Microsoft.AspNetCore.Http;

namespace EShop.Shared.Metrics;

public class MetricsMiddleware
{
    private readonly RequestDelegate _next;

    public MetricsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            var path = context.Request.Path.HasValue ? context.Request.Path.Value! : "unknown";
            var method = context.Request.Method;
            var statusCode = context.Response?.StatusCode.ToString() ?? "0";

            // Записываем количество запросов
            MetricRegistory.HttpRequestsTotal
                .WithLabels(method, path, statusCode)
                .Inc();

            // Записываем длительность запроса
            MetricRegistory.HttpRequestDuration
                .WithLabels(method, path)
                .Observe(stopwatch.Elapsed.TotalSeconds);
        }
    }
}
