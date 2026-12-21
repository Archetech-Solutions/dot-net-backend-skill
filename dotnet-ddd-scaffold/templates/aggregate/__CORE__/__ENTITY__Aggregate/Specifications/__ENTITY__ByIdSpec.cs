using Ardalis.Specification;

namespace __CORE__.__ENTITY__Aggregate.Specifications;

public sealed class __ENTITY__ByIdSpec : SingleResultSpecification<__ENTITY__>
{
    public __ENTITY__ByIdSpec(long id)
    {
        Query.Where(__ENTITYCAMEL__ => __ENTITYCAMEL__.Id == id);
    }
}
