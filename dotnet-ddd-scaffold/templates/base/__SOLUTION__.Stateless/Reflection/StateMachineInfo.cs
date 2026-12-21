namespace __SOLUTION__.Stateless.Reflection;

public class StateMachineInfo
{
    internal StateMachineInfo(IEnumerable<StateInfo> states, Type stateType, Type triggerType)
    {
        States = states?.ToList() ?? throw new ArgumentNullException(nameof(states));
        StateType = stateType;
        TriggerType = triggerType;
    }

    public IEnumerable<StateInfo> States { get; }

    public Type StateType { get; private set; }

    public Type TriggerType { get; private set; }

}