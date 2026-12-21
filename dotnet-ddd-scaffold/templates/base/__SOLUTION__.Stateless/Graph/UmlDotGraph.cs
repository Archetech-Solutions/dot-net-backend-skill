using __SOLUTION__.Stateless.Reflection;

namespace __SOLUTION__.Stateless.Graph;

public static class UmlDotGraph
{
    public static string Format(StateMachineInfo machineInfo)
    {
        var graph = new StateGraph(machineInfo);

        return graph.ToGraph(new UmlDotGraphStyle());
    }

}