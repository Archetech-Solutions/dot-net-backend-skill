namespace __SOLUTION__.Core.__X__.Commands;

// Request body for GraphQL mutations (POST): { query, variables, operationName }.
public class GraphQlCommand<T> where T : class
{
    public string Query { get; private set; } = string.Empty;
    public T? Variables { get; private set; }
    public string? OperationName { get; private set; }

    public static GraphQlCommand<T> Create(string query, T? variables, string? operationName = null)
        => new GraphQlCommand<T>
        {
            Query = query,
            Variables = variables,
            OperationName = operationName
        };
}
