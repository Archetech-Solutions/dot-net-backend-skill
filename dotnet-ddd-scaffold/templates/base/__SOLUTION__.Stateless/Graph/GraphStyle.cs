namespace __SOLUTION__.Stateless.Graph;

public abstract class GraphStyle
{
    internal abstract string GetPrefix();

    internal abstract string FormatOneState(State state);

    internal abstract string FormatOneCluster(SuperState stateInfo);

    internal abstract string FormatOneDecisionNode(string nodeName, string label);

    internal virtual List<string> FormatAllTransitions(List<Transition> transitions)
    {
        List<string> lines = new List<string>();

        foreach (var transit in transitions)
        {
            string line = null;
            if (transit is StayTransition stay)
            {
                if (!stay.ExecuteEntryExitActions)
                {
                    line = FormatOneTransition(stay.SourceState.NodeName, stay.Trigger.UnderlyingTrigger.ToString(),
                        null, stay.SourceState.NodeName, stay.Guards.Select(x => x.Description));
                }
                else if (stay.SourceState.EntryActions.Count() == 0)
                {
                    line = FormatOneTransition(stay.SourceState.NodeName, stay.Trigger.UnderlyingTrigger.ToString(),
                        null, stay.SourceState.NodeName, stay.Guards.Select(x => x.Description));
                }
                else
                {
                    line = FormatOneTransition(stay.SourceState.NodeName, stay.Trigger.UnderlyingTrigger.ToString(),
                        stay.SourceState.EntryActions, stay.SourceState.NodeName, stay.Guards.Select(x => x.Description));
                }
            }
            else
            {
                if (transit is FixedTransition fix)
                {
                    line = FormatOneTransition(fix.SourceState.NodeName, fix.Trigger.UnderlyingTrigger.ToString(),
                        fix.DestinationEntryActions.Select(x => x.Method.Description),
                        fix.DestinationState.NodeName, fix.Guards.Select(x => x.Description));
                }
                else
                {
                    if (transit is DynamicTransition dyn)
                    {
                        line = FormatOneTransition(dyn.SourceState.NodeName, dyn.Trigger.UnderlyingTrigger.ToString(),
                            dyn.DestinationEntryActions.Select(x => x.Method.Description),
                            dyn.DestinationState.NodeName, new List<string> { dyn.Criterion });
                    }
                    else
                        throw new ArgumentException("Unexpected transition type");
                }
            }
            if (line != null)
                lines.Add(line);
        }

        return lines;
    }
    
    internal virtual string FormatOneTransition(string sourceNodeName, string trigger, IEnumerable<string> actions, string destinationNodeName, IEnumerable<string> guards)
    {
        throw new InvalidOperationException("If you use IGraphStyle.FormatAllTransitions() you must implement an override of FormatOneTransition()");
    }
}