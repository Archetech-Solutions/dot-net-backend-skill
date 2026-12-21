namespace __SOLUTION__.Stateless.Reflection;

public class DynamicStateInfo
{
    public DynamicStateInfo(string destinationState, string criterion)
    {
        DestinationState = destinationState;
        Criterion = criterion;
    }

    public string DestinationState { get; set; }

    public string Criterion { get; set; }
}
