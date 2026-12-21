using __SOLUTION__.Stateless.Enums;
using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    private readonly IDictionary<TState, StateRepresentation> _stateConfiguration = new Dictionary<TState, StateRepresentation>();
    private readonly IDictionary<TTrigger, TriggerWithParameters> _triggerConfiguration = new Dictionary<TTrigger, TriggerWithParameters>();
    private readonly Func<TState> _stateAccessor;
    private readonly Action<TState> _stateMutator;
    private UnhandledTriggerAction _unhandledTriggerAction;
    private OnTransitionedEvent _onTransitionedEvent;
    private readonly FiringMode _firingMode;

    private class QueuedTrigger
    {
        public TTrigger Trigger { get; set; }
        public object[] Args { get; set; }
    }

    private readonly Queue<QueuedTrigger> _eventQueue = new Queue<QueuedTrigger>();
    private bool _firing;

    public StateMachine(Func<TState> stateAccessor, Action<TState> stateMutator) : this(stateAccessor, stateMutator, FiringMode.Queued)
    {
    }

    public StateMachine(TState initialState) : this(initialState, FiringMode.Queued)
    {
    }

    public StateMachine(Func<TState> stateAccessor, Action<TState> stateMutator, FiringMode firingMode) : this()
    {
        _stateAccessor = stateAccessor ?? throw new ArgumentNullException(nameof(stateAccessor));
        _stateMutator = stateMutator ?? throw new ArgumentNullException(nameof(stateMutator));

        _firingMode = firingMode;
    }

    public StateMachine(TState initialState, FiringMode firingMode) : this()
    {
        var reference = new StateReference { State = initialState };
        _stateAccessor = () => reference.State;
        _stateMutator = s => reference.State = s;

        _firingMode = firingMode; ;
    }

    StateMachine()
    {
        _unhandledTriggerAction = new UnhandledTriggerAction.Sync(DefaultUnhandledTriggerAction);
        _onTransitionedEvent = new OnTransitionedEvent();
    }

    public TState State
    {
        get
        {
            return _stateAccessor();
        }
        private set
        {
            _stateMutator(value);
        }
    }

    public IEnumerable<TTrigger> PermittedTriggers
    {
        get
        {
            return GetPermittedTriggers();
        }
    }

    public IEnumerable<TTrigger> GetPermittedTriggers(params object[] args)
    {
        return CurrentRepresentation.GetPermittedTriggers(args);
    }

    StateRepresentation CurrentRepresentation
    {
        get
        {
            return GetRepresentation(State);
        }
    }

    public StateMachineInfo GetInfo()
    {
        var representations = _stateConfiguration.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        var behaviours = _stateConfiguration.SelectMany(kvp => kvp.Value.TriggerBehaviours.SelectMany(b => b.Value.OfType<TransitioningTriggerBehaviour>().Select(tb => tb.Destination))).ToList();
        behaviours.AddRange(_stateConfiguration.SelectMany(kvp => kvp.Value.TriggerBehaviours.SelectMany(b => b.Value.OfType<ReentryTriggerBehaviour>().Select(tb => tb.Destination))).ToList());

        var reachable = behaviours
            .Distinct()
            .Except(representations.Keys)
            .Select(underlying => new StateRepresentation(underlying))
            .ToArray();

        foreach (var representation in reachable)
            representations.Add(representation.UnderlyingState, representation);

        var info = representations.ToDictionary(kvp => kvp.Key, kvp => StateInfo.CreateStateInfo(kvp.Value));

        foreach (var state in info)
            StateInfo.AddRelationships(state.Value, representations[state.Key], k => info[k]);

        return new StateMachineInfo(info.Values, typeof(TState), typeof(TTrigger));
    }

    StateRepresentation GetRepresentation(TState state)
    {
        if (!_stateConfiguration.TryGetValue(state, out StateRepresentation result))
        {
            result = new StateRepresentation(state);
            _stateConfiguration.Add(state, result);
        }

        return result;
    }

    public StateConfiguration Configure(TState state)
    {
        return new StateConfiguration(this, GetRepresentation(state), GetRepresentation);
    }

    public void Fire(TTrigger trigger)
    {
        InternalFire(trigger, new object[0]);
    }

    public void Fire<TArg0>(TriggerWithParameters<TArg0> trigger, TArg0 arg0)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));
        InternalFire(trigger.Trigger, arg0);
    }

    public void Fire<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, TArg0 arg0, TArg1 arg1)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));
        InternalFire(trigger.Trigger, arg0, arg1);
    }

    public void Fire<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, TArg0 arg0, TArg1 arg1, TArg2 arg2)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));
        InternalFire(trigger.Trigger, arg0, arg1, arg2);
    }

    public void Activate()
    {
        var representativeState = GetRepresentation(State);
        representativeState.Activate();
    }

    public void Deactivate()
    {
        var representativeState = GetRepresentation(State);
        representativeState.Deactivate();
    }

    void InternalFire(TTrigger trigger, params object[] args)
    {
        switch (_firingMode)
        {
            case FiringMode.Immediate:
                InternalFireOne(trigger, args);
                break;
            case FiringMode.Queued:
                InternalFireQueued(trigger, args);
                break;
            default:
                throw new InvalidOperationException("The firing mode has not been configured!");
        }
    }

    private void InternalFireQueued(TTrigger trigger, params object[] args)
    {
        if (_firing)
        {
            _eventQueue.Enqueue(new QueuedTrigger { Trigger = trigger, Args = args });
            return;
        }

        try
        {
            _firing = true;

            InternalFireOne(trigger, args);

            while (_eventQueue.Count != 0)
            {
                var queuedEvent = _eventQueue.Dequeue();
                InternalFireOne(queuedEvent.Trigger, queuedEvent.Args);
            }
        }
        finally
        {
            _firing = false;
        }
    }

    void InternalFireOne(TTrigger trigger, params object[] args)
    {
        if (_triggerConfiguration.TryGetValue(trigger, out TriggerWithParameters configuration))
            configuration.ValidateParameters(args);

        var source = State;
        var representativeState = GetRepresentation(source);

        if (!representativeState.TryFindHandler(trigger, args, out TriggerBehaviourResult result))
        {
            _unhandledTriggerAction.Execute(representativeState.UnderlyingState, trigger, result?.UnmetGuardConditions);
            return;
        }

        switch (result.Handler)
        {
            case IgnoredTriggerBehaviour _:
                return;
            
            case ReentryTriggerBehaviour handler:
                {
                    var transition = new Transition(source, handler.Destination, trigger);
                    HandleReentryTrigger(args, representativeState, transition);
                    break;
                }
            case DynamicTriggerBehaviour _ when (result.Handler.ResultsInTransitionFrom(source, args, out TState destination)):
                {
                    var transition = new Transition(source, destination, trigger);

                    HandleTransitioningTrigger(args, representativeState, transition);

                    break;
                }
            case TransitioningTriggerBehaviour _ when (result.Handler.ResultsInTransitionFrom(source, args, out TState destination)):
                {
                    var transition = new Transition(source, destination, trigger);

                    HandleTransitioningTrigger(args, representativeState, transition);

                    break;
                }
            case InternalTriggerBehaviour _:
                {
                    var transition = new Transition(source, source, trigger);
                    CurrentRepresentation.InternalAction(transition, args);
                    break;
                }
            default:
                throw new InvalidOperationException("State machine configuration incorrect, no handler for trigger.");
        }
    }

    private void HandleReentryTrigger(object[] args, StateRepresentation representativeState, Transition transition)
    {
        transition = representativeState.Exit(transition);
        State = transition.Destination;
        var newRepresentation = GetRepresentation(transition.Destination);

        if (!transition.Source.Equals(transition.Destination))
        {
            transition = new Transition(transition.Destination, transition.Destination, transition.Trigger);
            newRepresentation.Exit(transition);
        }

        _onTransitionedEvent.Invoke(transition);

        newRepresentation.Enter(transition, args);
    }

    private void HandleTransitioningTrigger(object[] args, StateRepresentation representativeState, Transition transition)
    {
        transition = representativeState.Exit(transition);

        State = transition.Destination;
        var newRepresentation = GetRepresentation(transition.Destination);

        if (newRepresentation.HasInitialTransition)
        {
            if (!newRepresentation.GetSubstates().Any(s => s.UnderlyingState.Equals(newRepresentation.InitialTransitionTarget)))
            {
                throw new InvalidOperationException($"The target ({newRepresentation.InitialTransitionTarget}) for the initial transition is not a substate.");
            }

            while (newRepresentation.GetSubstates().Any() && newRepresentation.HasInitialTransition)
            {
                var initialTransition = new Transition(transition.Source, newRepresentation.InitialTransitionTarget, transition.Trigger);
                newRepresentation = GetRepresentation(newRepresentation.InitialTransitionTarget);
                newRepresentation.Enter(initialTransition, args);
                State = newRepresentation.UnderlyingState;
            }
            
            _onTransitionedEvent.Invoke(transition);
        }
        else
        {
            
            _onTransitionedEvent.Invoke(transition);
            newRepresentation.Enter(transition, args);
        }
    }

    public void OnUnhandledTrigger(Action<TState, TTrigger> unhandledTriggerAction)
    {
        if (unhandledTriggerAction == null) throw new ArgumentNullException(nameof(unhandledTriggerAction));
        _unhandledTriggerAction = new UnhandledTriggerAction.Sync((s, t, c) => unhandledTriggerAction(s, t));
    }

    public void OnUnhandledTrigger(Action<TState, TTrigger, ICollection<string>> unhandledTriggerAction)
    {
        if (unhandledTriggerAction == null) throw new ArgumentNullException(nameof(unhandledTriggerAction));
        _unhandledTriggerAction = new UnhandledTriggerAction.Sync(unhandledTriggerAction);
    }

    public bool IsInState(TState state)
    {
        return CurrentRepresentation.IsIncludedIn(state);
    }

    public bool CanFire(TTrigger trigger)
    {
        return CurrentRepresentation.CanHandle(trigger);
    }

    public bool CanFire<TArg0, TArg1, TArg2, TArg3>(TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> trigger, TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
    {
        return CurrentRepresentation.CanHandle(trigger.Trigger, arg0, arg1, arg2, arg3);
    }

    public bool CanFire<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, TArg0 arg0, TArg1 arg1, TArg2 arg2)
    {
        return CurrentRepresentation.CanHandle(trigger.Trigger, arg0, arg1, arg2);
    }

    public bool CanFire<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, TArg0 arg0, TArg1 arg1)
    {
        return CurrentRepresentation.CanHandle(trigger.Trigger, arg0, arg1);
    }

    public override string ToString()
    {
        return string.Format(
            "StateMachine {{ State = {0}, PermittedTriggers = {{ {1} }}}}",
            State,
            string.Join(", ", GetPermittedTriggers().Select(t => t.ToString()).ToArray()));
    }

    public TriggerWithParameters<TArg0> SetTriggerParameters<TArg0>(TTrigger trigger)
    {
        var configuration = new TriggerWithParameters<TArg0>(trigger);
        SaveTriggerConfiguration(configuration);
        return configuration;
    }

    public TriggerWithParameters<TArg0, TArg1> SetTriggerParameters<TArg0, TArg1>(TTrigger trigger)
    {
        var configuration = new TriggerWithParameters<TArg0, TArg1>(trigger);
        SaveTriggerConfiguration(configuration);
        return configuration;
    }

    public TriggerWithParameters<TArg0, TArg1, TArg2> SetTriggerParameters<TArg0, TArg1, TArg2>(TTrigger trigger)
    {
        var configuration = new TriggerWithParameters<TArg0, TArg1, TArg2>(trigger);
        SaveTriggerConfiguration(configuration);
        return configuration;
    }

    public TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> SetTriggerParameters<TArg0, TArg1, TArg2, TArg3>(TTrigger trigger)
    {
        var configuration = new TriggerWithParameters<TArg0, TArg1, TArg2, TArg3>(trigger);
        SaveTriggerConfiguration(configuration);
        return configuration;
    }

    void SaveTriggerConfiguration(TriggerWithParameters trigger)
    {
        if (_triggerConfiguration.ContainsKey(trigger.Trigger))
            throw new InvalidOperationException(
                string.Format(StateMachineResources.CannotReconfigureParameters, trigger));

        _triggerConfiguration.Add(trigger.Trigger, trigger);
    }

    void DefaultUnhandledTriggerAction(TState state, TTrigger trigger, ICollection<string> unmetGuardConditions)
    {
        var source = state;
        var representativeState = GetRepresentation(source);

        if (unmetGuardConditions?.Any() ?? false)
            throw new InvalidOperationException(
                string.Format(
                    StateMachineResources.NoTransitionsUnmetGuardConditions,
                    trigger, state, string.Join(", ", unmetGuardConditions)));

        throw new InvalidOperationException(
            string.Format(
                StateMachineResources.NoTransitionsPermitted,
                trigger, state));
    }

    public void OnTransitioned(Action<Transition> onTransitionAction)
    {
        if (onTransitionAction == null) throw new ArgumentNullException(nameof(onTransitionAction));
        _onTransitionedEvent.Register(onTransitionAction);
    }
}