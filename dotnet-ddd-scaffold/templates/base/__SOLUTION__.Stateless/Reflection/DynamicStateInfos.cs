namespace __SOLUTION__.Stateless.Reflection;

public class DynamicStateInfos : List<DynamicStateInfo>
{
    public void Add(string destinationState, string criterion)
    {
        base.Add(new DynamicStateInfo(destinationState, criterion));
    }

    public void Add<TState>(TState destinationState, string criterion)
    {
        base.Add(new DynamicStateInfo(destinationState.ToString(), criterion));
    }
}