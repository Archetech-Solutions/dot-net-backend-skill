namespace __SOLUTION__.Stateless.Reflection;

public class IgnoredTransitionInfo : TransitionInfo
{
    internal static IgnoredTransitionInfo Create<TState, TTrigger>(StateMachine<TState, TTrigger>.IgnoredTriggerBehaviour behaviour)
    {
        var transition = new IgnoredTransitionInfo
        {
            Trigger = new TriggerInfo(behaviour.Trigger),
            GuardConditionsMethodDescriptions = (behaviour.Guard == null)
                ? new List<InvocationInfo>() : behaviour.Guard.Conditions.Select(c => c.MethodDescription)
        };

        return transition;
    }

    private IgnoredTransitionInfo() { }
}