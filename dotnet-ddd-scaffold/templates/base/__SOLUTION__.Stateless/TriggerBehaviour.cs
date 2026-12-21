namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    internal abstract class TriggerBehaviour
    {
        readonly TransitionGuard _guard;

        protected TriggerBehaviour(TTrigger trigger, TransitionGuard guard)
        {
            _guard = guard ?? TransitionGuard.Empty;
            Trigger = trigger;
        }

        public TTrigger Trigger { get; }

        internal TransitionGuard Guard => _guard;

        internal ICollection<Func<object[], bool>> Guards => _guard.Guards;

        public bool GuardConditionsMet(params object[] args) => _guard.GuardConditionsMet(args);

        public ICollection<string> UnmetGuardConditions(object[] args) => _guard.UnmetGuardConditions(args);

        public abstract bool ResultsInTransitionFrom(TState source, object[] args, out TState destination);
    }
}