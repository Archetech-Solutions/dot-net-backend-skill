namespace __SOLUTION__.SharedKernel.Extensions;

public static class DomainGuidExtension
{
    public static bool IsEmpty(this Guid value)
    {
        return value == null || value == Guid.Empty;
    }
}