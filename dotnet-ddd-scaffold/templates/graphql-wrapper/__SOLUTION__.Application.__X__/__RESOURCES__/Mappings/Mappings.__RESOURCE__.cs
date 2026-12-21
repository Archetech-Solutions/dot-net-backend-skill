using __SOLUTION__.Application.__X__.__RESOURCES__;
using __SOLUTION__.Core.__X__.__RESOURCE__;

namespace __SOLUTION__.Application.__X__;

public static partial class Mappings
{
    public static class __RESOURCE__
    {
        public static __RESOURCE__Record To__RESOURCE__Record(__RESOURCE__ResponseRecord data)
            => new(data.Id, data.Name);
    }
}
