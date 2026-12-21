using System.Reflection;
using System.Runtime.CompilerServices;

namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    public partial class StateConfiguration
    {
        public StateConfiguration InternalTransitionAsyncIf(TTrigger trigger, Func<bool> guard, Func<Transition, Task> entryAction)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));
            if (!entryAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(entryAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger, guard, (t, args) => entryAction(t)));
            return this;
        }

        public StateConfiguration InternalTransitionAsyncIf(TTrigger trigger, Func<bool> guard, Func<Task> internalAction)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));
            if (!internalAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(internalAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger, guard, (t, args) => internalAction()));
            return this;
        }

        public StateConfiguration InternalTransitionAsyncIf<TArg0>(TTrigger trigger, Func<bool> guard, Func<Transition, Task> internalAction)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));
            if (!internalAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(internalAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger, guard, (t, args) => internalAction(t)));
            return this;
        }

        public StateConfiguration InternalTransitionAsyncIf<TArg0>(TriggerWithParameters<TArg0> trigger, Func<bool> guard, Func<TArg0, Transition, Task> internalAction)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));
            if (!internalAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(internalAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger.Trigger, guard, (t, args) => internalAction(ParameterConversion.Unpack<TArg0>(args, 0), t)));
            return this;
        }

        public StateConfiguration InternalTransitionAsyncIf<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<bool> guard, Func<TArg0, TArg1, Transition, Task> internalAction)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));
            if (!internalAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(internalAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger.Trigger, guard, (t, args) => internalAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1), t)));
            return this;
        }

        public StateConfiguration InternalTransitionAsyncIf<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<bool> guard, Func<TArg0, TArg1, TArg2, Transition, Task> internalAction)
        {
            if (internalAction == null) throw new ArgumentNullException(nameof(internalAction));
            if (!internalAction.GetMethodInfo().IsDefined(typeof(AsyncStateMachineAttribute), false))
            {
                throw new ArgumentException("The supplied method is not tagged 'async'", nameof(internalAction));
            }
            _representation.AddTriggerBehaviour(new InternalTriggerBehaviour.Async(trigger.Trigger, guard, (t, args) => internalAction(
                ParameterConversion.Unpack<TArg0>(args, 0),
                ParameterConversion.Unpack<TArg1>(args, 1),
                ParameterConversion.Unpack<TArg2>(args, 2), t)));
            return this;
        }

        public StateConfiguration InternalTransitionAsync(TTrigger trigger, Func<Transition, Task> entryAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, entryAction);
        }
        
        
        public StateConfiguration InternalTransitionAsync(TTrigger trigger, Func<Task> internalAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, internalAction);
        }
        

        public StateConfiguration InternalTransitionAsync<TArg0>(TTrigger trigger, Func<Transition, Task> internalAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, internalAction);
        }
      
        public StateConfiguration InternalTransitionAsync<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, Transition, Task> internalAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, internalAction);
        }

        public StateConfiguration InternalTransitionAsync<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, Transition, Task> internalAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, internalAction);
        }

        
        public StateConfiguration InternalTransitionAsync<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, Transition, Task> internalAction)
        {
            return InternalTransitionAsyncIf(trigger, () => true, internalAction);
        }

        public StateConfiguration OnActivateAsync(Func<Task> activateAction, string activateActionDescription = null)
        {
            _representation.AddActivateAction(
                () => activateAction(),
                Reflection.InvocationInfo.Create(activateAction, activateActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnDeactivateAsync(Func<Task> deactivateAction, string deactivateActionDescription = null)
        {
            _representation.AddDeactivateAction(
                () => deactivateAction(),
                Reflection.InvocationInfo.Create(deactivateAction, deactivateActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryAsync(Func<Task> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                (t, args) => entryAction(),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;

        }

        public StateConfiguration OnEntryAsync(Func<Transition, Task> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                (t, args) => entryAction(t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync(TTrigger trigger, Func<Task> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger,
                (t, args) => entryAction(),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        
        public StateConfiguration OnEntryFromAsync(TTrigger trigger, Func<Transition, Task> entryAction, string entryActionDescription = null)
        {
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger,
                (t, args) => entryAction(t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0>(TriggerWithParameters<TArg0> trigger, Func<TArg0, Transition, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(
                trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        
        public StateConfiguration OnEntryFromAsync<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0, TArg1>(TriggerWithParameters<TArg0, TArg1> trigger, Func<TArg0, TArg1, Transition, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0, TArg1, TArg2, TArg3>(TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> trigger, Func<TArg0, TArg1, TArg2, TArg3, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2),
                    ParameterConversion.Unpack<TArg3>(args, 3)),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnEntryFromAsync<TArg0, TArg1, TArg2>(TriggerWithParameters<TArg0, TArg1, TArg2> trigger, Func<TArg0, TArg1, TArg2, Transition, Task> entryAction, string entryActionDescription = null)
        {
            if (trigger == null) throw new ArgumentNullException(nameof(trigger));
            if (entryAction == null) throw new ArgumentNullException(nameof(entryAction));

            _representation.AddEntryAction(trigger.Trigger,
                (t, args) => entryAction(
                    ParameterConversion.Unpack<TArg0>(args, 0),
                    ParameterConversion.Unpack<TArg1>(args, 1),
                    ParameterConversion.Unpack<TArg2>(args, 2), t),
                Reflection.InvocationInfo.Create(entryAction, entryActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        public StateConfiguration OnExitAsync(Func<Task> exitAction, string exitActionDescription = null)
        {
            if (exitAction == null) throw new ArgumentNullException(nameof(exitAction));

            _representation.AddExitAction(
                t => exitAction(),
                Reflection.InvocationInfo.Create(exitAction, exitActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
            return this;
        }

        //            /// <summary>
        //            /// Specify an asynchronous action that will execute when transitioning from
        //            /// the configured state.
        //            /// </summary>
        //            /// <param name="exitAction">Action to execute, providing details of the transition.</param>
        //            /// <param name="exitActionDescription">Action description.</param>
        //            /// <returns>The receiver.</returns>
        //            public StateConfiguration OnExitAsync(Func<Transition, Task> exitAction, string exitActionDescription = null)
        //            {
        //                _representation.AddExitAction(
        //                    t => exitAction(),
        //                    Reflection.InvocationInfo.Create(exitAction, exitActionDescription, Reflection.InvocationInfo.Timing.Asynchronous));
        //                return this;
        //            }

    }
}