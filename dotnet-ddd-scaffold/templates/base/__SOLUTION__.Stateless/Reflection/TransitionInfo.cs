namespace __SOLUTION__.Stateless.Reflection;

public abstract class TransitionInfo
{
    public TriggerInfo Trigger { get; protected set; }

    public IEnumerable<InvocationInfo> GuardConditionsMethodDescriptions;
}