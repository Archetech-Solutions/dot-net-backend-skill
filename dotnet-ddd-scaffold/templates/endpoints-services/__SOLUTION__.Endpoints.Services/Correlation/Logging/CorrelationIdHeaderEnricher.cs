using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace __SOLUTION__.Endpoints.Services.Correlation.Logging;

public class CorrelationIdHeaderEnricher : ILogEventEnricher
{
    private const string CorrelationIdPropertyName = "CorrelationId";
    private readonly string _headerKey;
    private readonly IHttpContextAccessor _contextAccessor;

    public CorrelationIdHeaderEnricher(string headerKey) : this(headerKey, new HttpContextAccessor())
    {
    }

    internal CorrelationIdHeaderEnricher(string headerKey, IHttpContextAccessor contextAccessor)
    {
        _headerKey = headerKey;
        _contextAccessor = contextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        if (_contextAccessor.HttpContext == null)
            return;

        var correlationId = GetCorrelationId(_contextAccessor.HttpContext);

        var correlationIdProperty = new LogEventProperty(CorrelationIdPropertyName, new ScalarValue(correlationId));

        logEvent.AddOrUpdateProperty(correlationIdProperty);
    }

    private string GetCorrelationId(HttpContext context)
    {
        var header = string.Empty;

        if (context.Request.Headers.TryGetValue(_headerKey, out var values))
        {
            header = values.FirstOrDefault();
        }
        else if (context.Response.Headers.TryGetValue(_headerKey, out values))
        {
            header = values.FirstOrDefault();
        }

        var correlationId = string.IsNullOrEmpty(header)
            ? Guid.NewGuid().ToString()
            : header;

        if (!context.Response.Headers.ContainsKey(_headerKey))
        {
            context.Response.Headers.Add(_headerKey, correlationId);
        }

        return correlationId;
    }
}
