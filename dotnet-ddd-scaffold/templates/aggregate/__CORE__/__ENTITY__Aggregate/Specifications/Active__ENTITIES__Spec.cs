using Ardalis.Specification;

namespace __CORE__.__ENTITY__Aggregate.Specifications;

public sealed class Active__ENTITIES__Spec : Specification<__ENTITY__>
{
    public Active__ENTITIES__Spec()
    {
        Query.Where(__ENTITYCAMEL__ => __ENTITYCAMEL__.IsActive)
             .OrderBy(__ENTITYCAMEL__ => __ENTITYCAMEL__.Name);
    }
}
