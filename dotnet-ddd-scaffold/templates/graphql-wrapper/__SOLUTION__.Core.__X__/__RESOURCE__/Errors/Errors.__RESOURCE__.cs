using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Core.__X__;

public static partial class Errors
{
    public static class __RESOURCE__
    {
        public static Error IdDoesNotExist(long id) => Error.NotFound(code: "__RESOURCE__.IdDoesNotExist", description: $"__RESOURCE__ Id {id} does not exist.");
        public static Error Create__RESOURCE__Errors(string error) => Error.Validation(code: "__RESOURCE__.Create__RESOURCE__Errors", error);
    }
}
