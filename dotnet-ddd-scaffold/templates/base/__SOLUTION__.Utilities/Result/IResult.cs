namespace __SOLUTION__.Utilities.Result;

public interface IResult
{
    List<Error>? Errors { get; }

    bool IsError { get; }

    Error FirstError { get; }
}