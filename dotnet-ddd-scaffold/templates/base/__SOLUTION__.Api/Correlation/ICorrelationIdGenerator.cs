namespace __SOLUTION__.Api.Correlation;

public interface ICorrelationIdGenerator
{
    string Get();
    string Set(string correlationId);
}
