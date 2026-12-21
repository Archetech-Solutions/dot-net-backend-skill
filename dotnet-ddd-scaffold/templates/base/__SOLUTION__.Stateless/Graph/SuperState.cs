namespace __SOLUTION__.Stateless.Graph;

public class SuperState : State
{
    /// <summary>
    /// List of states that are a substate of this state
    /// </summary>
    public List<State> SubStates { get; } = new List<State>();

    internal SuperState(Reflection.StateInfo stateInfo)
        : base(stateInfo)
    {

    }
}