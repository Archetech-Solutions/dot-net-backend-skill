using __SOLUTION__.Utilities.Result;

namespace __CORE__;

public static partial class Errors
{
    public static class __ENTITY__
    {
        public static Error IdDoesNotExist(long id) => Error.NotFound(code: "__ENTITY__.IdDoesNotExist", description: $"__ENTITY__ Id {id} does not exist.");
        public static Error DuplicateName(string name) => Error.Validation(code: "__ENTITY__.DuplicateName", description: $"__ENTITY__ '{name}' already exists.");
    }
}
