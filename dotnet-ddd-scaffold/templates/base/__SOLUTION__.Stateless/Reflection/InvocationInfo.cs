namespace __SOLUTION__.Stateless.Reflection;

public class InvocationInfo
{
    readonly string _description;

    internal enum Timing
    {
        Synchronous,

        Asynchronous
    }
    readonly Timing _timing;

    internal static InvocationInfo Create(Delegate method, string description, Timing timing = Timing.Synchronous)
    {
        return new InvocationInfo(method?.TryGetMethodName(), description, timing);
    }

    InvocationInfo(string methodName, string description, Timing timing)
    {
        MethodName = methodName;
        _description = description;
        _timing = timing;
    }

    public string MethodName { get; private set; }

    static public string DefaultFunctionDescription { get; set; } = "Function";

    public string Description
    {
        get
        {
            if (_description != null)
                return _description;
            if (MethodName.IndexOfAny(new char[] { '<', '>', '`' }) >= 0)
                return DefaultFunctionDescription;
            return MethodName ?? "<null>";
        }
    }

    public bool IsAsync => (_timing == Timing.Asynchronous);
}