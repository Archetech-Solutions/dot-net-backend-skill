using System.ComponentModel;

namespace __SOLUTION__.Core.UserAggregate;

public enum RoleValue
{
    [Description("administrator")]
    Administrator,

    [Description("developer")]
    Developer,

    [Description("api-client")]
    ApiClient,

}
