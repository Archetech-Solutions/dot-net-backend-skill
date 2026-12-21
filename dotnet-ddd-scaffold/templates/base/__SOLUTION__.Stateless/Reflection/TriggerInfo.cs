namespace __SOLUTION__.Stateless.Reflection;

public class TriggerInfo
{
    internal TriggerInfo(object underlyingTrigger)
    {
        UnderlyingTrigger = underlyingTrigger;
    }

    public object UnderlyingTrigger { get; }

    public override string ToString()
    {
        return UnderlyingTrigger?.ToString() ?? "<null>";
    }
}