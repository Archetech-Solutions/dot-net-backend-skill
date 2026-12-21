using FluentValidation.Results;
using __SOLUTION__.SharedKernel.IntegrationEventBase.Events;

namespace __SOLUTION__.SharedKernel.IntegrationEventBase.Commands;

public abstract class Command : Message
{
    public DateTime TimeStamp { get; protected set; }
    public ValidationResult ValidationResult { get; set; }

    protected Command()
    {
        TimeStamp = DateTime.Now;
    }
}