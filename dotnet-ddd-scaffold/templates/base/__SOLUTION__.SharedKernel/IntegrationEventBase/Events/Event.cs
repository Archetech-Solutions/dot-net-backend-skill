namespace __SOLUTION__.SharedKernel.IntegrationEventBase.Events;

public abstract class Event
{
    public DateTime TimeStamps { get; protected set; }
    protected Event()
    {
        TimeStamps = DateTime.Now;
    }
}