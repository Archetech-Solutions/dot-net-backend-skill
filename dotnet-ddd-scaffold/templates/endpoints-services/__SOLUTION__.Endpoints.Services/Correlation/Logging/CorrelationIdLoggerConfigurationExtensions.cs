using Serilog.Configuration;
using Serilog;

namespace __SOLUTION__.Endpoints.Services.Correlation.Logging;

public static class CorrelationIdLoggerConfigurationExtensions
{
    public static LoggerConfiguration WithCorrelationIdHeader(
        this LoggerEnrichmentConfiguration enrichmentConfiguration,
        string headerKey
    )
    {
        if (enrichmentConfiguration == null) throw new ArgumentNullException(nameof(enrichmentConfiguration));
        return enrichmentConfiguration.With(new CorrelationIdHeaderEnricher(headerKey));
    }
}
