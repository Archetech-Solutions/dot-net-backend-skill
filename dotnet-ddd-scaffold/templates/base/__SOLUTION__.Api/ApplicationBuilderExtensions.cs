using Microsoft.AspNetCore.Builder;
using __SOLUTION__.Api.Correlation;

namespace __SOLUTION__.Api;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseCorrelationIdMiddleware(this IApplicationBuilder applicationBuilder)
    {
        return applicationBuilder.UseMiddleware<CorrelationIdMiddleware>();
    }
}
