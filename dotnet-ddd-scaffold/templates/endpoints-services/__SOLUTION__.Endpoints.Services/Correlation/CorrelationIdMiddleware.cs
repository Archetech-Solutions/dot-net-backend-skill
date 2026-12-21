using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace __SOLUTION__.Endpoints.Services.Correlation;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public static readonly string Header = "X-Correlation-Id";
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext httpContext, ICorrelationIdGenerator correlationIdGenerator)
    {
        var correlationId = GetCorrelationIdTrace(httpContext.Request, correlationIdGenerator);
        AddCorrelationIdToResponse(httpContext, correlationId);
        await _next(httpContext);
    }

    private static string GetCorrelationIdTrace(HttpRequest request, ICorrelationIdGenerator correlationIdGenerator)
    {
        if (request.Headers.TryGetValue(Header, out var correlationId))
        {
            if (StringValues.IsNullOrEmpty(correlationId))
                return GenerateCorrelationId(request, correlationIdGenerator);

            correlationIdGenerator.Set(correlationId.ToString());
            return correlationId.ToString();
        }

        return GenerateCorrelationId(request, correlationIdGenerator);
    }

    private static string GenerateCorrelationId(HttpRequest request, ICorrelationIdGenerator correlationIdGenerator)
    {
        var correlationId = correlationIdGenerator.Get();
        request.Headers.Add(Header, new[] { correlationId });
        return correlationId;
    }

    private static void AddCorrelationIdToResponse(HttpContext httpContext, string correlationId)
    {
        httpContext.Response.OnStarting(() =>
        {
            if (!httpContext.Response.Headers.ContainsKey(Header))
            {
                httpContext.Response.Headers.Add(Header, new[] { correlationId });
            }
            return Task.CompletedTask;
        });
    }
}
