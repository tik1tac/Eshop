using Microsoft.AspNetCore.Http;

namespace EShop.Shared.Logs;

public class CorrelationIdHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CorrelationIdHandler(IHttpContextAccessor accessor) => _httpContextAccessor = accessor;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var ctx = _httpContextAccessor.HttpContext;
        if (ctx != null && ctx.Request.Headers.TryGetValue(CorrelationIdMiddleware.HeaderName, out var cid))
        {
            if (!request.Headers.Contains(CorrelationIdMiddleware.HeaderName))
                request.Headers.Add(CorrelationIdMiddleware.HeaderName, cid.ToString());
        }
        return base.SendAsync(request, ct);
    }
}
