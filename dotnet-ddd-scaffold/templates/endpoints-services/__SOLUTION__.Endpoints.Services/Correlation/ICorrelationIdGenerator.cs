namespace __SOLUTION__.Endpoints.Services.Correlation;

public interface ICorrelationIdGenerator
{
    string Get();
    string Set(string correlationId);
}
