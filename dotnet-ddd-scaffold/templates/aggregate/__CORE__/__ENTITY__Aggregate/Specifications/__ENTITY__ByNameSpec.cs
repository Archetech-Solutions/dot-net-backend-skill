using Ardalis.GuardClauses;
using Ardalis.Specification;

namespace __CORE__.__ENTITY__Aggregate.Specifications;

public sealed class __ENTITY__ByNameSpec : SingleResultSpecification<__ENTITY__>
{
    public __ENTITY__ByNameSpec(string name)
    {
        Guard.Against.NullOrEmpty(name);
        Query.Where(__ENTITYCAMEL__ => __ENTITYCAMEL__.Name == name);
    }
}
