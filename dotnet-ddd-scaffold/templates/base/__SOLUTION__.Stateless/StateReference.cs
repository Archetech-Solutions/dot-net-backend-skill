namespace __SOLUTION__.Stateless;

public partial class StateMachine<TState, TTrigger>
{
    internal class StateReference
    {
        public TState State { get; set; }
    }
}