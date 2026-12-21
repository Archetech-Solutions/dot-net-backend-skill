using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

class Decision : State
{
    public InvocationInfo Method { get; private set; }

    internal Decision(InvocationInfo method, int num)
        : base("Decision" + num.ToString())
    {
        Method = method;
    }
}