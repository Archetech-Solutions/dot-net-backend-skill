using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

public class StayTransition : Transition
{
    public IEnumerable<InvocationInfo> Guards { get; private set; }

    public StayTransition(State sourceState, TriggerInfo trigger, IEnumerable<InvocationInfo> guards, bool executeEntryExitActions)
        : base(sourceState, trigger)
    {
        ExecuteEntryExitActions = executeEntryExitActions;
        Guards = guards;
    }
}