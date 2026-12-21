using System.Reflection;

namespace __SOLUTION__.Stateless;

internal static class ReflectionExtensions
{
    public static Assembly GetAssembly(this Type type)
    {
        #if PORTABLE_REFLECTION
            return type.GetTypeInfo().Assembly;
        #else
            return type.Assembly;
        #endif
    }
    public static bool IsAssignableFrom(this Type type, Type otherType)
    {
        #if PORTABLE_REFLECTION
            return type.GetTypeInfo().IsAssignableFrom(otherType.GetTypeInfo());
        #else
            return type.IsAssignableFrom(otherType);
        #endif
    }

    public static MethodInfo TryGetMethodInfo(this Delegate del)
    {
        #if PORTABLE_REFLECTION
            return del?.GetMethodInfo();
        #else
            return del?.Method;
        #endif
    }

    public static string TryGetMethodName(this Delegate del)
    {
        return TryGetMethodInfo(del)?.Name;
    }
}