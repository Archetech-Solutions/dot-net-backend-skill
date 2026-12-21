using __SOLUTION__.Core.__X__.__RESOURCE__.Commands;
using __SOLUTION__.Core.__X__.__RESOURCE__.MutationVariables.Variables;

namespace __SOLUTION__.Core.__X__.__RESOURCE__.Extensions;

// Command -> GraphQL input mapping lives next to the command.
public static class __RESOURCE__Extensions
{
    public static Create__RESOURCE__Variable ToCreate__RESOURCE__Variable(this Add__RESOURCE__Command command)
        => new Create__RESOURCE__Variable
        {
            Name = command.Name
        };
}
