using Ardalis.GuardClauses;
using MediatR;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Users.Queries;
public sealed class GetRoleListQueryHandler : IRequestHandler<GetRoleListQuery, Result<GetRoleListQueryResponse>>
{
    public async Task<Result<GetRoleListQueryResponse>> Handle(GetRoleListQuery request, CancellationToken cancellationToken)
    {
        var roles = Role.AllRoles.OrderBy(x => x.Name).ToList();
        Guard.Against.Null(roles);

        var response = GetRoleListQueryResponse.Create();
        response.Roles = roles.ConvertAll(r => new RoleRecord(r.Id, r.Name, r.Description, r.Value));

        return await Task.FromResult(response);
    }
}
