using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

public class DynamicTransition : Transition
{
    public State DestinationState { get; private set; }

    public string Criterion { get; private set; }

    public DynamicTransition(State sourceState, State destinationState, TriggerInfo trigger, string criterion)
        : base(sourceState, trigger)
    {
        DestinationState = destinationState;
        Criterion = criterion;
    }
}