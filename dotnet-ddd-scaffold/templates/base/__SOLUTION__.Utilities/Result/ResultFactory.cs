namespace __SOLUTION__.Utilities.Result;

public static class ResultFactory
{
    public static Result<TValue> From<TValue>(TValue value)
    {
        return value;
    }
}