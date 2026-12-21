using Ardalis.GuardClauses;
using Ardalis.Specification;

namespace __SOLUTION__.Core.UserAggregate.Specifications;

public class UserByEmailWithAccessSpec : SingleResultSpecification<User>
{
    public UserByEmailWithAccessSpec(string emailAddress)
    {
        Guard.Against.NullOrEmpty(emailAddress);

        Query
            .Where(x => x.EmailAddress == emailAddress)
            .Include(x => x.UserRoles);
    }
}
