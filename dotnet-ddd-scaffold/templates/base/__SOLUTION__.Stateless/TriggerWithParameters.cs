namespace __SOLUTION__.Stateless;

partial class StateMachine<TState, TTrigger>
{
    public abstract class TriggerWithParameters
    {
        readonly TTrigger _underlyingTrigger;
        readonly Type[] _argumentTypes;

        public TriggerWithParameters(TTrigger underlyingTrigger, params Type[] argumentTypes)
        {
            _underlyingTrigger = underlyingTrigger;
            _argumentTypes = argumentTypes ?? throw new ArgumentNullException(nameof(argumentTypes));
        }

        public TTrigger Trigger { get { return _underlyingTrigger; } }

        public void ValidateParameters(object[] args)
        {
            if (args == null) throw new ArgumentNullException(nameof(args));

            ParameterConversion.Validate(args, _argumentTypes);
        }
    }

    public class TriggerWithParameters<TArg0> : TriggerWithParameters
    {
        public TriggerWithParameters(TTrigger underlyingTrigger)
            : base(underlyingTrigger, typeof(TArg0))
        {
        }
    }
    
    public class TriggerWithParameters<TArg0, TArg1> : TriggerWithParameters
    {
        public TriggerWithParameters(TTrigger underlyingTrigger)
            : base(underlyingTrigger, typeof(TArg0), typeof(TArg1))
        {
        }
    }

    public class TriggerWithParameters<TArg0, TArg1, TArg2> : TriggerWithParameters
    {
        public TriggerWithParameters(TTrigger underlyingTrigger)
            : base(underlyingTrigger, typeof(TArg0), typeof(TArg1), typeof(TArg2))
        {
        }
    }
    
    public class TriggerWithParameters<TArg0, TArg1, TArg2, TArg3> : TriggerWithParameters
    {
        public TriggerWithParameters(TTrigger underlyingTrigger)
            : base(underlyingTrigger, typeof(TArg0), typeof(TArg1), typeof(TArg2), typeof(TArg3))
        {
        }
    }
}