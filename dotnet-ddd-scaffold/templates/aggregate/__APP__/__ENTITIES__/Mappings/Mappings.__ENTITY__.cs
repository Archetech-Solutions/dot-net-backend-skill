using __APP__.__ENTITIES__;
using __ENTITY__Entity = __CORE__.__ENTITY__Aggregate.__ENTITY__;

namespace __APP__;

public static partial class Mappings
{
    public static class __ENTITY__
    {
        public static __ENTITY__Record To__ENTITY__Record(__ENTITY__Entity data)
            => new(data.Id, data.GuidId, data.Name, data.IsActive);

        public static List<__ENTITY__Record> To__ENTITY__Records(IEnumerable<__ENTITY__Entity> data)
            => data.Select(To__ENTITY__Record).ToList();
    }
}
