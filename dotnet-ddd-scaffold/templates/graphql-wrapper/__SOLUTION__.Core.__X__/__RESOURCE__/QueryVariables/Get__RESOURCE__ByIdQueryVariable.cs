namespace __SOLUTION__.Core.__X__.__RESOURCE__.QueryVariables;

// Property names serialize camelCase and must match the $variables of the query.
public class Get__RESOURCE__ByIdQueryVariable
{
    public long Id { get; private set; }

    public static Get__RESOURCE__ByIdQueryVariable Create(long id)
        => new Get__RESOURCE__ByIdQueryVariable { Id = id };
}
