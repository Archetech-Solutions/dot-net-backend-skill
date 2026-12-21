namespace __SOLUTION__.SharedKernel.Extensions;

public static class DomainStringExtension
{
    public static bool IsNumeric(this string input)
    {
        return int.TryParse(input, out _);
    }
}