namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IApplicationContext
{
    public string CurrentUser { get; init; }
    public string CorrelationId { get; init; }
}
