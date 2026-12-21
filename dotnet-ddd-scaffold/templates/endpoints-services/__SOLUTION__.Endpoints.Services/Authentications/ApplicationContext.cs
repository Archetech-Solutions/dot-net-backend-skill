using Microsoft.AspNetCore.Http;
using __SOLUTION__.Endpoints.Services.Correlation;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Endpoints.Services.Authentications;

public class ApplicationContext : IApplicationContext
{
    public string CurrentUser { get; init; }
    public string CorrelationId { get; init; }

    public ApplicationContext(IHttpContextAccessor httpContextAccessor)
    {
        if (httpContextAccessor.HttpContext != null)
        {
            CurrentUser = httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "anonymous";
            if (httpContextAccessor.HttpContext != null &&
                httpContextAccessor.HttpContext.Request.Headers.TryGetValue(CorrelationIdMiddleware.Header, out var headerValue))
            {
                CorrelationId = headerValue.ToString();
            }
            else
            {
                CorrelationId = Guid.NewGuid().ToString();
            }
        }
        else
        {
            CurrentUser = "anonymous";
            CorrelationId = Guid.NewGuid().ToString();
        }
    }
}
