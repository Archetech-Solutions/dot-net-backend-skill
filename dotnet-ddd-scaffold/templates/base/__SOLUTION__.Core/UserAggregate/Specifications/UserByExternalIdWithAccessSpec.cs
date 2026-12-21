using Ardalis.GuardClauses;
using Ardalis.Specification;

namespace __SOLUTION__.Core.UserAggregate.Specifications;

public class UserByExternalIdWithAccessSpec : SingleResultSpecification<User>
{
    public UserByExternalIdWithAccessSpec(string externalId)
    {
        Guard.Against.NullOrEmpty(externalId);

        Query
            .Where(x => x.ExternalId.ToLower() == externalId.ToLower())
            .Include(x => x.UserRoles)
            .AsSplitQuery();
    }
}
