using Microsoft.Graph.Models;

namespace __SOLUTION__.Api.Controllers.Users;

public class UpdateUserRequest
{
    public string DisplayName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public List<int> Roles { get; set; } = new();

    public UpdateUserRequest() { }
}
