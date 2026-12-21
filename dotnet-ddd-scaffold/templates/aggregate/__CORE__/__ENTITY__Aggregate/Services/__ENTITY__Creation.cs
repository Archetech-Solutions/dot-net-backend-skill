using __SOLUTION__.Utilities.Result;

namespace __CORE__.__ENTITY__Aggregate.Services;

// Domain services are static and stateless: no repositories, no I/O.
public static class __ENTITY__Creation
{
    public static Result<__ENTITY__> CreateOrReactivate(string name, __ENTITY__? existingValue)
    {
        if (existingValue is not null)
        {
            if (existingValue.IsActive)
                return Errors.__ENTITY__.DuplicateName(name);

            existingValue.Reactivate();
            return existingValue;
        }

        return __ENTITY__.Create(name);
    }
}
