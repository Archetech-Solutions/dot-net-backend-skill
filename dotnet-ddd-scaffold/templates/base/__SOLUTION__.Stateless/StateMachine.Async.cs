using __SOLUTION__.Stateless.Enums;

namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    public Task ActivateAsync()
    {
        var representativeState = GetRepresentation(State);
        return representativeState.ActivateAsync();
    }

    public Task DeactivateAsync()
    {
        var representativeState = GetRepresentation(State);
        return representativeState.DeactivateAsync();
    }

    public Task FireAsync(TTrigger trigger)
    {
        return InternalFireAsync(trigger, new object[0]);
    }

    public Task FireAsync<TArg0>(TriggerWithParameters<TArg0> trigger, TArg0 arg0)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));

        return InternalFireAsync(trigger.Trigger, arg0);
    }

    public Task FireAsync<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, TArg0 arg0, TArg1 arg1)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));

        return InternalFireAsync(trigger.Trigger, arg0, arg1);
    }

    public Task FireAsync<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, TArg0 arg0, TArg1 arg1, TArg2 arg2)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));

        return InternalFireAsync(trigger.Trigger, arg0, arg1, arg2);
    }

    public Task FireAsync<TArg0, TArg1, TArg2, TArg3>(TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> trigger, TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
    {
        if (trigger == null) throw new ArgumentNullException(nameof(trigger));

        return InternalFireAsync(trigger.Trigger, arg0, arg1, arg2, arg3);
    }

    async Task InternalFireAsync(TTrigger trigger, params object[] args)
    {
        switch (_firingMode)
        {
            case FiringMode.Immediate:
                await InternalFireOneAsync(trigger, args);
                break;
            case FiringMode.Queued:
                await InternalFireQueuedAsync(trigger, args);
                break;
            default:
                // If something is completely messed up we let the user know ;-)
                throw new InvalidOperationException("The firing mode has not been configured!");
        }
    }

    async Task InternalFireQueuedAsync(TTrigger trigger, params object[] args)
    {
        if (_firing)
        {
            _eventQueue.Enqueue(new QueuedTrigger { Trigger = trigger, Args = args });
            return;
        }

        try
        {
            _firing = true;

            await InternalFireOneAsync(trigger, args).ConfigureAwait(false);

            while (_eventQueue.Count != 0)
            {
                var queuedEvent = _eventQueue.Dequeue();
                await InternalFireOneAsync(queuedEvent.Trigger, queuedEvent.Args).ConfigureAwait(false);
            }
        }
        finally
        {
            _firing = false;
        }
    }
    async Task InternalFireOneAsync(TTrigger trigger, params object[] args)
    {
        if (_triggerConfiguration.TryGetValue(trigger, out var configuration))
            configuration.ValidateParameters(args);

        var source = State;
        var representativeState = GetRepresentation(source);

        if (!representativeState.TryFindHandler(trigger, args, out var result))
        {
            await _unhandledTriggerAction.ExecuteAsync(representativeState.UnderlyingState, trigger, result?.UnmetGuardConditions).ConfigureAwait(false);
            return;
        }
        
        if (result.Handler is IgnoredTriggerBehaviour)
        {
            return;
        }

        if (result.Handler is ReentryTriggerBehaviour handler)
        {
            var transition = new Transition(source, handler.Destination, trigger);
            transition = await representativeState.ExitAsync(transition);
            State = transition.Destination;
            var newRepresentation = GetRepresentation(transition.Destination);

            if (!source.Equals(transition.Destination))
            {
                transition = new Transition(handler.Destination, handler.Destination, trigger);
                await newRepresentation.ExitAsync(transition);
            }

            await _onTransitionedEvent.InvokeAsync(new Transition(source, handler.Destination, trigger));

            await newRepresentation.EnterAsync(transition, args);
        }
        
        else if (result.Handler.ResultsInTransitionFrom(source, args, out var destination))
        {
            var transition = new Transition(source, destination, trigger);

            transition = await representativeState.ExitAsync(transition).ConfigureAwait(false);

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
                    var initialTransition = new Transition(source, newRepresentation.InitialTransitionTarget, trigger);
                    newRepresentation = GetRepresentation(newRepresentation.InitialTransitionTarget);
                    await newRepresentation.EnterAsync(initialTransition, args);
                    State = newRepresentation.UnderlyingState;
                }
                
                await _onTransitionedEvent.InvokeAsync(new Transition(source, destination, trigger));
            }
            else
            {
                await _onTransitionedEvent.InvokeAsync(new Transition(source, destination, trigger));

                await newRepresentation.EnterAsync(transition, args);
            }
        }
        else
        {
            var transition = new Transition(source, destination, trigger);

            await CurrentRepresentation.InternalActionAsync(transition, args).ConfigureAwait(false);
        }
    }

    public void OnUnhandledTriggerAsync(Func<TState, TTrigger, Task> unhandledTriggerAction)
    {
        if (unhandledTriggerAction == null) throw new ArgumentNullException(nameof(unhandledTriggerAction));
        _unhandledTriggerAction = new UnhandledTriggerAction.Async((s, t, c) => unhandledTriggerAction(s, t));
    }

    public void OnUnhandledTriggerAsync(Func<TState, TTrigger, ICollection<string>, Task> unhandledTriggerAction)
    {
        if (unhandledTriggerAction == null) throw new ArgumentNullException(nameof(unhandledTriggerAction));
        _unhandledTriggerAction = new UnhandledTriggerAction.Async(unhandledTriggerAction);
    }

    public void OnTransitionedAsync(Func<Transition, Task> onTransitionAction)
    {
        if (onTransitionAction == null) throw new ArgumentNullException(nameof(onTransitionAction));
        _onTransitionedEvent.Register(onTransitionAction);
    }
}