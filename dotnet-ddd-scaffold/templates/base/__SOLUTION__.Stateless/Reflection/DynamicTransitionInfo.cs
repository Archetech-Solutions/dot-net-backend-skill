namespace __SOLUTION__.Stateless.Reflection;

public class DynamicTransitionInfo : TransitionInfo
{
    internal InvocationInfo DestinationStateSelectorDescription { get; private set; }
    internal DynamicStateInfos PossibleDestinationStates { get; private set; }

    internal static DynamicTransitionInfo Create<TTrigger>(TTrigger trigger, IEnumerable<InvocationInfo> guards,
        InvocationInfo selector, DynamicStateInfos possibleStates)
    {
        var transition = new DynamicTransitionInfo
        {
            Trigger = new TriggerInfo(trigger),
            GuardConditionsMethodDescriptions = guards ?? new List<InvocationInfo>(),
            DestinationStateSelectorDescription = selector,
            PossibleDestinationStates = possibleStates // behaviour.PossibleDestinationStates?.Select(x => x.ToString()).ToArray()
        };

        return transition;
    }

    private DynamicTransitionInfo() { }
}