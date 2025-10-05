using System.Diagnostics;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

using Serilog;

namespace EShop.Shared.Logs;

public class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        if (!ctx.Request.Headers.TryGetValue(HeaderName, out StringValues cid) || StringValues.IsNullOrEmpty(cid))
        {
            cid = Guid.NewGuid().ToString("N");
            ctx.Request.Headers[HeaderName] = cid;
        }

        ctx.Response.Headers[HeaderName] = cid;

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", cid.ToString()))
        {
            var activity = Activity.Current ?? new Activity("incoming-request");
            if (activity.Id is null) activity.Start();
            activity.SetTag("correlation.id", cid.ToString());

            Log.Debug("CorrelationId set: {CorrelationId}", cid.ToString());
            await _next(ctx);
        }
    }
}
