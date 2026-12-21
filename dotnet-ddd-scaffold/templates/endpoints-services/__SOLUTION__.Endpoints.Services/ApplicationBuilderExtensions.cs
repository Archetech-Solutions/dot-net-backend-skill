using Microsoft.AspNetCore.Builder;
using __SOLUTION__.Endpoints.Services.Correlation;

namespace __SOLUTION__.Endpoints.Services;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseCorrelationIdMiddleware(this IApplicationBuilder applicationBuilder)
    {
        return applicationBuilder.UseMiddleware<CorrelationIdMiddleware>();
    }
}
