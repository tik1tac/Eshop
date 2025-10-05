using System.Net;
using System.Text.Json;

using EShop.Shared.Logs;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

using Serilog;

namespace CatalogService.Core.Exceptions;

public class ExceptionHandlingMiddlware : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            KeyNotFoundException => HttpStatusCode.NotFound,
            _ => HttpStatusCode.InternalServerError
        };

        Log.Error(exception, "Unhandled exception. Path={Path} Status={Status}",
            httpContext.Request.Path, (int)statusCode);
        
        var problem = new
        {
            Status = (int)statusCode,
            Title = exception.Message,
            Detail = exception.StackTrace,
            traceId = httpContext.TraceIdentifier,
            correlationId = httpContext.Response.Headers[CorrelationIdMiddleware.HeaderName].ToString()
        };

        var json = JsonSerializer.Serialize(problem);
        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = (int)statusCode;
        await httpContext.Response.WriteAsync(json);
        
        return true;
    }
}
