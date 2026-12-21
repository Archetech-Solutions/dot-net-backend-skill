namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    public partial class StateConfiguration
    {
        private readonly StateMachine<TState, TTrigger> _machine;
        readonly StateRepresentation _representation;
        readonly Func<TState, StateRepresentation> _lookup;

        internal StateConfiguration(StateMachine<TState, TTrigger> machine, StateRepresentation representation, Func<TState, StateRepresentation> lookup)
        {
            _machine = machine;
            _representation = representation;
            _lookup = lookup;
        }

        public TState State { get { return _representation.UnderlyingState; } }

        public StateMachine<TState, TTrigger> Machine { get { return _machine; } }

        public StateConfiguration Permit(TTrigger trigger, TState destinationState)
        {
            EnforceNotIdentityTransition(destinationState);
            return InternalPermit(trigger, destinationState);
        }

        public StateConfiguration InternalTransition(TTrigger trigger, Action<Transition> entryAction)
        {
            return InternalTransitionIf(trigger, t => true, entryAction);
        }

        public StateConfiguration InternalTransitionIf(TTrigger trigger, Func<object[], bool> guard, Action<Transition> entryAction, string guardDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger, guard, (t, args) => entryAction(t), guardDescription));
            return this;
        }

        public StateConfiguration InternalTransition(TTrigger trigger, Action internalAction)
        {
            return InternalTransitionIf(trigger, t => true, internalAction);
        }

        public StateConfiguration InternalTransitionIf(TTrigger trigger, Func<object[], bool> guard, Action internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger, guard, (t, args) => internalAction(), guardDescription));
            return this;
        }

        public StateConfiguration InternalTransitionIf<TArg0>(TTrigger trigger, Func<object[], bool> guard, Action<Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger, guard, (t, args) => internalAction(t), guardDescription));
            return this;
        }

        public StateConfiguration InternalTransition<TArg0>(TTrigger trigger, Action<Transition> internalAction)
        {
            return InternalTransitionIf(trigger, t => true, internalAction);
        }

        public StateConfiguration InternalTransition<TArg0>(TriggerWithParameters<TArg0> trigger, Action<TArg0, Transition> internalAction)
        {
            return InternalTransitionIf(trigger, t => true, internalAction);
        }

        public StateConfiguration InternalTransitionIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, bool> guard, Action<TArg0, Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger.Trigger, TransitionGuard.ToPackedGuard(guard), (t, args) => internalAction(ParameterConversion.Unpack<TArg0>(args, 0), t), guardDescription));
            return this;
        }

        public StateConfiguration InternalTransition<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger,
            Action<TArg0, TArg1, Transition> internalAction)
        {
            return InternalTransitionIf(trigger, t => true, internalAction);
        }

        public StateConfiguration InternalTransitionIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<object[], bool> guard, Action<TArg0, TArg1, Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger.Trigger, guard, (t, args) => internalAction(
                 ParameterConversion.Unpack<TArg0>(args, 0),
                 ParameterConversion.Unpack<TArg1>(args, 1), t),
                 guardDescription));
            return this;
        }

        public StateConfiguration InternalTransitionIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, bool> guard, Action<TArg0, TArg1, Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(
                trigger.Trigger,
                TransitionGuard.ToPackedGuard(guard),
                (t, args) => internalAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1), t),
                guardDescription
                ));
            return this;
        }

        public StateConfiguration InternalTransitionIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<object[], bool> guard, Action<TArg0, TArg1, TArg2, Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger.Trigger, guard, (t, args) => internalAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1),
                ParameterConversion.Unpack<TArg2>(args, 2), t),
                guardDescription));
            return this;
        }

        public StateConfiguration InternalTransitionIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, bool> guard, Action<TArg0, TArg1, TArg2, Transition> internalAction, string guardDescription = null)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));

            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Sync(trigger.Trigger, TransitionGuard.ToPackedGuard(guard), (t, args) => internalAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1),
                ParameterConversion.Unpack<TArg2>(args, 2), t),
                guardDescription));
            return this;
        }

        public StateConfiguration InternalTransition<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Action<TArg0, TArg1, TArg2, Transition> internalAction)
        {
            return InternalTransitionIf(trigger, t => true, internalAction);
        }

        public StateConfiguration PermitIf(TTrigger trigger, TState destinationState, Func<bool> guard, string guardDescription = null)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger,
                destinationState,
                new TransitionGuard(guard, guardDescription));
        }


        public StateConfiguration PermitIf(TTrigger trigger, TState destinationState, params Tuple<Func<bool>, string>[] guards)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger,
                destinationState,
                new TransitionGuard(guards));
        }

        
        public StateConfiguration PermitIf<TArg0>(TriggerWithParameters<TArg0> trigger, TState destinationState, Func<TArg0, bool> guard, string guardDescription = null)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription));
        }

        public StateConfiguration PermitIf<TArg0>(TriggerWithParameters<TArg0> trigger, TState destinationState, params Tuple<Func<TArg0, bool>, string>[] guards)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, TState destinationState, Func<TArg0, TArg1, bool> guard, string guardDescription = null)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription));
        }

        public StateConfiguration PermitIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, TState destinationState, params Tuple<Func<TArg0, TArg1, bool>, string>[] guards)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }


        public StateConfiguration PermitIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, TState destinationState, Func<TArg0, TArg1, TArg2, bool> guard, string guardDescription = null)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription));
        }

        public StateConfiguration PermitIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, TState destinationState, params Tuple<Func<TArg0, TArg1, TArg2, bool>, string>[] guards)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitIf<TArg0, TArg1, TArg2, TArg3>(TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> trigger, TState destinationState, params Tuple<Func<TArg0, TArg1, TArg2, TArg3, bool>, string>[] guards)
        {
            EnforceNotIdentityTransition(destinationState);

            return InternalPermitIf(
                trigger.Trigger,
                destinationState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitReentry(TTrigger trigger)
        {
            return InternalPermitReentryIf(trigger, _representation.UnderlyingState, null);
        }

        public StateConfiguration PermitReentryIf(TTrigger trigger, Func<bool> guard, string guardDescription = null)
        {
            return InternalPermitReentryIf(
                trigger,
                _representation.UnderlyingState,
                new TransitionGuard(guard, guardDescription));
        }

        public StateConfiguration PermitReentryIf(TTrigger trigger, params Tuple<Func<bool>, string>[] guards)
        {
            return InternalPermitReentryIf(
                trigger,
                _representation.UnderlyingState,
                new TransitionGuard(guards));
        }

        public StateConfiguration PermitReentryIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, bool> guard, string guardDescription = null)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
            );
        }

        public StateConfiguration PermitReentryIf<TArg0>(TriggerWithParameters<TArg0> trigger, params Tuple<Func<TArg0, bool>, string>[] guards)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitReentryIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, bool> guard, string guardDescription = null)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
            );
        }

        public StateConfiguration PermitReentryIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, params Tuple<Func<TArg0, TArg1, bool>, string>[] guards)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitReentryIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, bool> guard, string guardDescription = null)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
            );
        }

        public StateConfiguration PermitReentryIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, params Tuple<Func<TArg0, TArg1, TArg2, bool>, string>[] guards)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration PermitReentryIf<TArg0, TArg1, TArg2, TArg3>(TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> trigger, params Tuple<Func<TArg0, TArg1, TArg2, TArg3, bool>, string>[] guards)
        {
            return InternalPermitReentryIf(
                trigger.Trigger,
                _representation.UnderlyingState,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards))
            );
        }

        public StateConfiguration Ignore(TTrigger trigger)
        {
            // return IgnoreIf(trigger, NoGuard);
            // Enforce.ArgumentNotNull(guard, nameof(guard));
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger,
                    null));
            return this;
        }

        public StateConfiguration IgnoreIf(TTrigger trigger, Func<bool> guard, string guardDescription = null)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger,
                    new TransitionGuard(guard, guardDescription)
                    ));
            return this;
        }

        public StateConfiguration IgnoreIf(TTrigger trigger, params Tuple<Func<bool>, string>[] guards)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger,
                    new TransitionGuard(guards)));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, bool> guard, string guardDescription = null)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
                ));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0>(TriggerWithParameters<TArg0> trigger, params Tuple<Func<TArg0, bool>, string>[] guards)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuards(guards))));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0, TArgo1>(TriggerWithParameters<TArg0, TArgo1> trigger, Func<TArg0, TArgo1, bool> guard, string guardDescription = null)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
                ));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, params Tuple<Func<TArg0, TArg1, bool>, string>[] guards)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuards(guards))));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, bool> guard, string guardDescription = null)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription)
                ));
            return this;
        }

        public StateConfiguration IgnoreIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, params Tuple<Func<TArg0, TArg1, TArg2, bool>, string>[] guards)
        {
            _representation.AddTriggerBehaviour(
                new IgnoredTriggerBehaviour(
                    trigger.Trigger,
                    new TransitionGuard(TransitionGuard.ToPackedGuards(guards))));
            return this;
        }

        public StateConfiguration OnActivate(Action activateAction, string activateActionDescription = null)
        {
            _representation.AddActivateAction(
                activateAction,
                Reflection.InvocationInfo.Create(activateAction, activateActionDescription));
            return this;
        }

        public StateConfiguration OnDeactivate(Action deactivateAction, string deactivateActionDescription = null)
        {
            _representation.AddDeactivateAction(
                deactivateAction,
                Reflection.InvocationInfo.Create(deactivateAction, deactivateActionDescription));
            return this;
        }

        public StateConfiguration OnEntry(Action entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                (t, args) => entryAction(),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;

        }

        public StateConfiguration OnEntry(Action<Transition> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                (t, args) => entryAction(t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;
        }

        public StateConfiguration OnEntryFrom(TTrigger trigger, Action entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger,
                (t, args) => entryAction(),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;

        }

        public StateConfiguration OnEntryFrom(TTrigger trigger, Action<Transition> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger,
                (t, args) => entryAction(t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;
        }

        public StateConfiguration OnEntryFrom<TArg0>(TriggerWithParameters<TArg0> trigger, Action<TArg0> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;

        }

        public StateConfiguration OnEntryFrom<TArg0>(TriggerWithParameters<TArg0> trigger, Action<TArg0, Transition> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;
        }

        public StateConfiguration OnEntryFrom<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Action<TArg0, TArg1> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;

        }

        public StateConfiguration OnEntryFrom<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Action<TArg0, TArg1, Transition> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger, (t, args) => entryAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;
        }

        public StateConfiguration OnEntryFrom<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Action<TArg0, TArg1, TArg2> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger, (t, args) => entryAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1),
                ParameterConversion.Unpack<TArg2>(args, 2)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;

        }

        public StateConfiguration OnEntryFrom<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Action<TArg0, TArg1, TArg2, Transition> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger, (t, args) => entryAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1),
                ParameterConversion.Unpack<TArg2>(args, 2), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription));
            return this;
        }

        public StateConfiguration OnExit(Action exitAction, string exitActionDescription = null)
        {
            if (exitAction == null) throw new ArgumentNullException(nameof(exitAction));

            _representation.AddExitAction(
                t => exitAction(),
                Reflection.InvocationInfo.Create(exitAction, exitActionDescription));
            return this;
        }

        public StateConfiguration OnExit(Action<Transition> exitAction, string exitActionDescription = null)
        {
            _representation.AddExitAction(
                exitAction,
                Reflection.InvocationInfo.Create(exitAction, exitActionDescription));
            return this;
        }

        public StateConfiguration SubstateOf(TState superstate)
        {
            var State = _representation.UnderlyingState;

            // Check for accidental identical cyclic configuration
            if (State.Equals(superstate))
            {
                throw new ArgumentException($"Configuring {State} as a substate of {superstate} creates an illegal cyclic configuration.");
            }

            // Check for accidental identical nested cyclic configuration
            var superstates = new HashSet<TState> { State };

            // Build list of super states and check for
            var activeRepresentation = _lookup(superstate);
            while (activeRepresentation.Superstate != null)
            {
                // Check if superstate is already added to hashset
                if (superstates.Contains(activeRepresentation.Superstate.UnderlyingState))
                    throw new ArgumentException($"Configuring {State} as a substate of {superstate} creates an illegal nested cyclic configuration.");

                superstates.Add(activeRepresentation.Superstate.UnderlyingState);
                activeRepresentation = _lookup(activeRepresentation.Superstate.UnderlyingState);
            }

            // The check was OK, we can add this
            var superRepresentation = _lookup(superstate);
            _representation.Superstate = superRepresentation;
            superRepresentation.AddSubstate(_representation);
            return this;
        }

        public StateConfiguration PermitDynamic(TTrigger trigger, Func<TState> destinationStateSelector,
            string destinationStateSelectorDescription = null, Reflection.DynamicStateInfos possibleDestinationStates = null)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            _representation.AddTriggerBehaviour(
                new DynamicTriggerBehaviour(trigger,
                    args => destinationStateSelector(),
                    null,           // No transition guard
                    Reflection.DynamicTransitionInfo.Create(trigger,
                        null,       // No guards
                        Reflection.InvocationInfo.Create(destinationStateSelector, destinationStateSelectorDescription),
                        possibleDestinationStates
                    )
                ));
            return this;
        }

        public StateConfiguration PermitDynamic<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, TState> destinationStateSelector,
            string destinationStateSelectorDescription = null)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            if (trigger == null) throw new ArgumentNullException(nameof(trigger));

            _representation.AddTriggerBehaviour(
                new DynamicTriggerBehaviour(trigger.Trigger,
                    args => destinationStateSelector(
                        ParameterConversion.Unpack<TArg0>(args, 0)),
                    null,       // No transition guards
                    Reflection.DynamicTransitionInfo.Create(trigger.Trigger,
                        null,    // No guards
                        Reflection.InvocationInfo.Create(destinationStateSelector, destinationStateSelectorDescription),
                        null)        // Possible states not specified
                ));
            return this;

        }

        public StateConfiguration PermitDynamic<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger,
            Func<TArg0, TArg1, TState> destinationStateSelector, string destinationStateSelectorDescription = null)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            if (trigger == null) throw new ArgumentNullException(nameof(trigger));

            _representation.AddTriggerBehaviour(
                new DynamicTriggerBehaviour(trigger.Trigger, args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                null,       // No transition guard
                Reflection.DynamicTransitionInfo.Create(trigger.Trigger,
                    null,       // No guards
                    Reflection.InvocationInfo.Create(destinationStateSelector, destinationStateSelectorDescription),
                    null)       // Possible states not defined
            ));
            return this;

        }

        public StateConfiguration PermitDynamic<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger,
            Func<TArg0, TArg1, TArg2, TState> destinationStateSelector, string destinationStateSelectorDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            _representation.AddTriggerBehaviour(
                new DynamicTriggerBehaviour(trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                null,       // No transition guard
                Reflection.DynamicTransitionInfo.Create(trigger.Trigger,
                    null,       // No guards
                    Reflection.InvocationInfo.Create(destinationStateSelector, destinationStateSelectorDescription),
                    null)       // Possible states not defined
                ));
            return this;
        }

        public StateConfiguration PermitDynamicIf(TTrigger trigger, Func<TState> destinationStateSelector,
            Func<bool> guard, string guardDescription = null)
        {
            return PermitDynamicIf(trigger, destinationStateSelector, null, guard, guardDescription);
        }

        public StateConfiguration PermitDynamicIf(TTrigger trigger, Func<TState> destinationStateSelector,
            string destinationStateSelectorDescription, Func<bool> guard, string guardDescription = null)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger,
                args => destinationStateSelector(),
                destinationStateSelectorDescription,
                new TransitionGuard(guard, guardDescription),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf(TTrigger trigger, Func<TState> destinationStateSelector, params Tuple<Func<bool>, string>[] guards)
        {
            return PermitDynamicIf(trigger, destinationStateSelector, null, guards);
        }

        public StateConfiguration PermitDynamicIf(TTrigger trigger, Func<TState> destinationStateSelector,
            string destinationStateSelectorDescription, params Tuple<Func<bool>, string>[] guards)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger,
                args => destinationStateSelector(),
                destinationStateSelectorDescription,
                new TransitionGuard(guards),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, TState> destinationStateSelector, Func<bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                null,    // destinationStateSelectorString
                new TransitionGuard(guard, guardDescription),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, TState> destinationStateSelector, params Tuple<Func<bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                null,
                new TransitionGuard(guards),
                null);
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, TState> destinationStateSelector, Func<bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                null,    // destinationStateSelectorString
                new TransitionGuard(guard, guardDescription),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, TState> destinationStateSelector, params Tuple<Func<bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                null,
                new TransitionGuard(guards),
                null);
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, TState> destinationStateSelector, Func<bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                null,    // destinationStateSelectorString
                new TransitionGuard(guard, guardDescription),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, TState> destinationStateSelector, params Tuple<Func<bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                null,
                new TransitionGuard(guards),
                null);
        }

        public StateConfiguration PermitDynamicIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, TState> destinationStateSelector, Func<TArg0, bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                null,    // destinationStateSelectorString
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, TState> destinationStateSelector, params Tuple<Func<TArg0, bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                null,    // destinationStateSelectorString
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards)),
                null);      // List of possible destination states not specified
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, TState> destinationStateSelector, Func<TArg0, TArg1, bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                null,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription),
                null);
        }

        public StateConfiguration PermitDynamicIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, TState> destinationStateSelector, Tuple<Func<TArg0, TArg1, bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                null,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards)),
                null);
        }

        
        public StateConfiguration PermitDynamicIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, TState> destinationStateSelector, Func<TArg0, TArg1, TArg2, bool> guard, string guardDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                null,
                new TransitionGuard(TransitionGuard.ToPackedGuard(guard), guardDescription),
                null);
        }

        
        public StateConfiguration PermitDynamicIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, TState> destinationStateSelector, Tuple<Func<TArg0, TArg1, TArg2, bool>, string>[] guards)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));

            return InternalPermitDynamicIf(
                trigger.Trigger,
                args => destinationStateSelector(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                null,
                new TransitionGuard(TransitionGuard.ToPackedGuards(guards)),
                null);      
        }

        void EnforceNotIdentityTransition(TState destination)
        {
            if (destination.Equals(_representation.UnderlyingState))
            {
                throw new ArgumentException(StateConfigurationResources.SelfTransitionsEitherIgnoredOrReentrant);
            }
        }

        StateConfiguration InternalPermit(TTrigger trigger, TState destinationState)
        {
            _representation.AddTriggerBehaviour(new TransitioningTriggerBehaviour(trigger, destinationState, null));
            return this;
        }

        StateConfiguration InternalPermitIf(TTrigger trigger, TState destinationState, TransitionGuard transitionGuard)
        {
            _representation.AddTriggerBehaviour(new TransitioningTriggerBehaviour(trigger, destinationState, transitionGuard));
            return this;
        }
        StateConfiguration InternalPermitReentryIf(TTrigger trigger, TState destinationState, TransitionGuard transitionGuard)
        {
            _representation.AddTriggerBehaviour(new ReentryTriggerBehaviour(trigger, destinationState, transitionGuard));
            return this;
        }
        StateConfiguration InternalPermitDynamicIf(TTrigger trigger, Func<object[], TState> destinationStateSelector,
            string destinationStateSelectorDescription, TransitionGuard transitionGuard, Reflection.DynamicStateInfos possibleDestinationStates)
        {
            if (destinationStateSelector == null) throw new ArgumentNullException(nameof(destinationStateSelector));
            if (transitionGuard == null) throw new ArgumentNullException(nameof(transitionGuard));

            _representation.AddTriggerBehaviour(new DynamicTriggerBehaviour(trigger,
                destinationStateSelector,
                transitionGuard,
                Reflection.DynamicTransitionInfo.Create(trigger,
                    transitionGuard.Conditions.Select(x => x.MethodDescription),
                    Reflection.InvocationInfo.Create(destinationStateSelector, destinationStateSelectorDescription),
                    possibleDestinationStates)
                ));
            return this;
        }
        
        public StateConfiguration InitialTransition(TState targetState)
        {
            if (_representation.HasInitialTransition) throw new InvalidOperationException($"This state has already been configured with an inital transition ({_representation.InitialTransitionTarget}).");
            if (targetState.Equals(State)) throw new ArgumentException("Setting the current state as the target destination state is not allowed.", nameof(targetState));

            _representation.SetInitialTransition(targetState);
            return this;
        }
    }
}