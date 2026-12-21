using Ardalis.Specification;

namespace __SOLUTION__.Core.UserAggregate.Specifications;

public class UserByIdWithAccessSpec : SingleResultSpecification<User>
{
    public long Id { get; private set; } //Needed for unit tests only

    public UserByIdWithAccessSpec(long id)
    {
        Id = id;
        Query
            .Where(x => x.Id == id)
            .Include(x => x.UserRoles)
            .AsSplitQuery();
    }
}
