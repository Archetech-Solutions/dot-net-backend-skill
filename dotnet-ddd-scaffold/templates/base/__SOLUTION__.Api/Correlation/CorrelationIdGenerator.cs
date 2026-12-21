namespace __SOLUTION__.Api.Correlation;

public sealed class CorrelationIdGenerator : ICorrelationIdGenerator
{
    private string correlationId = Guid.NewGuid().ToString();

    public string Get() => correlationId;

    public string Set(string correlationId) => this.correlationId = correlationId;
}
