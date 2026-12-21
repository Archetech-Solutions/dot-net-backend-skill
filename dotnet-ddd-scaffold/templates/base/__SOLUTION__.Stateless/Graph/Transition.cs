using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

public class Transition
{
    public TriggerInfo Trigger { get; private set; }

    public List<ActionInfo> DestinationEntryActions = new List<ActionInfo>();

    public bool ExecuteEntryExitActions { get; protected set; } = true;

    public State SourceState { get; private set; }

    public Transition(State sourceState, TriggerInfo trigger)
    {
        SourceState = sourceState;
        Trigger = trigger;
    }
}