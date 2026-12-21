using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

public class State
{
    public SuperState SuperState { get; set; } = null;

    public List<Transition> Leaving { get; } = new List<Transition>();

    public List<Transition> Arriving { get; } = new List<Transition>();

    public string NodeName { get; private set; }

    public string StateName { get; private set; }

    public List<string> EntryActions { get; private set; } = new List<string>();

    public List<string> ExitActions { get; private set; } = new List<string>();

    internal State(StateInfo stateInfo)
    {
        NodeName = stateInfo.UnderlyingState.ToString();
        StateName = stateInfo.UnderlyingState.ToString();

        // Only include entry actions that aren't specific to a trigger
        foreach (var entryAction in stateInfo.EntryActions)
        {
            if (entryAction.FromTrigger == null)
                EntryActions.Add(entryAction.Method.Description);
        }

        foreach (var exitAction in stateInfo.ExitActions)
            ExitActions.Add(exitAction.Description);
    }

    internal State(string nodeName)
    {
        NodeName = nodeName;
        StateName = null;
    }
}