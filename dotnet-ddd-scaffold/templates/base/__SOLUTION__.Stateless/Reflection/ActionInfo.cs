namespace __SOLUTION__.Stateless.Reflection;

public class ActionInfo
{
    public InvocationInfo Method { get; internal set; }

    public string FromTrigger { get; internal set; }

    internal static ActionInfo Create<TState, TTrigger>(StateMachine<TState, TTrigger>.EntryActionBehavior entryAction)
    {
        StateMachine<TState, TTrigger>.EntryActionBehavior.SyncFrom<TTrigger> syncFrom = entryAction as StateMachine<TState, TTrigger>.EntryActionBehavior.SyncFrom<TTrigger>;

        if (syncFrom != null)
            return new ActionInfo(entryAction.Description, syncFrom.Trigger.ToString());
        else
            return new ActionInfo(entryAction.Description, null);
    }
    public ActionInfo(InvocationInfo method, string fromTrigger)
    {
        Method = method;
        FromTrigger = fromTrigger;
    }
}