namespace __SOLUTION__.Utilities.Result;

public sealed class Result<TValue> : IResult
{
    private readonly TValue? _value = default;
    private readonly List<Error>? _errors = null;

    private readonly Error NoFirstError = Error.Unexpected(
        code: "Result.NoFirstError",
        description: "First error cannot be retrieved from a successful Result.");

    private readonly Error NoErrors = Error.Unexpected(
        code: "Result.NoErrors",
        description: "Error list cannot be retrieved from a successful Result.");


    public bool IsError { get; }
    public bool IsSuccess => !IsError;

  
    public List<Error> Errors => IsError ? _errors! : new List<Error> { NoErrors };

  
    public List<Error> ErrorsOrEmptyList => IsError ? _errors! : new();

    public static Result<TValue> From(List<Error> errors)
    {
        return errors;
    }

    public TValue Value
    {
        get
        {
            if (IsError)
                throw new InvalidOperationException($"Cannot access value when in error state: '{ FirstError }'");

            if (_value == null)
                throw new InvalidOperationException($"Cannot access value, null is not allowed");

            return _value!;
        }
    }


   
    public Error FirstError
    {
        get
        {
            if (!IsError)
            {
                return NoFirstError;
            }

            return _errors![0];
        }
    }

    private Result(Error error)
    {
        _errors = new List<Error> { error };
        IsError = true;
    }

    private Result(List<Error> errors)
    {
        _errors = errors;
        IsError = true;
    }

    private Result(TValue value)
    {
        _value = value;
        IsError = false;
    }

    
    public static implicit operator Result<TValue>(TValue value)
    {
        return new Result<TValue>(value);
    }

    
    public static implicit operator Result<TValue>(Error error)
    {
        return new Result<TValue>(error);
    }

    
    public static implicit operator Result<TValue>(List<Error> errors)
    {
        return new Result<TValue>(errors);
    }
    
    public static implicit operator Result<TValue>(Error[] errors)
    {
        return new Result<TValue>(errors.ToList());
    }

    public void Switch(Action<TValue> onSuccess, Action<List<Error>> onError)
    {
        if (IsError)
        {
            onError(Errors);
            return;
        }

        onSuccess(Value);
    }

    public async Task SwitchAsync(Func<TValue, Task> onSuccess, Func<List<Error>, Task> onError)
    {
        if (IsError)
        {
            await onError(Errors).ConfigureAwait(false);
            return;
        }

        await onSuccess(Value).ConfigureAwait(false);
    }

    public void SwitchFirst(Action<TValue> onSuccess, Action<Error> onError)
    {
        if (IsError)
        {
            onError(FirstError);
            return;
        }

        onSuccess(Value);
    }

    public async Task SwitchFirstAsync(Func<TValue, Task> onSuccess, Func<Error, Task> onError)
    {
        if (IsError)
        {
            await onError(FirstError).ConfigureAwait(false);
            return;
        }

        await onSuccess(Value).ConfigureAwait(false);
    }

    public TResult Match<TResult>(Func<TValue, TResult> onSuccess, Func<List<Error>, TResult> onError)
    {
        if (IsError)
        {
            return onError(Errors);
        }

        return onSuccess(Value);
    }

    public async Task<TResult> MatchAsync<TResult>(Func<TValue, Task<TResult>> onSuccess, Func<List<Error>, Task<TResult>> onError)
    {
        if (IsError)
        {
            return await onError(Errors).ConfigureAwait(false);
        }

        return await onSuccess(Value).ConfigureAwait(false);
    }

    public TResult MatchFirst<TResult>(Func<TValue, TResult> onSuccess, Func<Error, TResult> onError)
    {
        if (IsError)
        {
            return onError(FirstError);
        }

        return onSuccess(Value);
    }

    public async Task<TResult> MatchFirstAsync<TResult>(Func<TValue, Task<TResult>> onSuccess, Func<Error, Task<TResult>> onError)
    {
        if (IsError)
        {
            return await onError(FirstError).ConfigureAwait(false);
        }

        return await onSuccess(Value).ConfigureAwait(false);
    }
}

public static class Result
{
    public static Result<TValue> From<TValue>(TValue value)
    {
        return value;
    }

    public static Success Success => default;
    public static Created Created => default;

    public static Deleted Deleted => default;

    public static Updated Updated => default;

   
    public static bool ResultsHasErrors(out List<Error> errors, params dynamic[] results)
    {
        errors = new List<Error>();

        foreach (var result in results)
        {
            if (result.IsError)
                errors.AddRange(result.Errors);
        }

        return errors.Any();
    }
    
    public static Result<TValue> SetFirstError<TValue>(Error error, Result<TValue> result)
    {
        //Do not add duplicate - Remove and then add at position 0
        if (result.Errors.Contains(error))
            result.Errors.Remove(error);

        result.Errors.Insert(0, error);
        return result;
    }
    
    public static Result<TValue> From<TValue>(Error firstError, List<Error> extraErrors)
    {
        var allErrors = new List<Error>() { firstError };
        allErrors.AddRange(extraErrors);

        var newResult = Result<TValue>.From(allErrors.Distinct().ToList());

        return newResult;
    }


}