namespace __SOLUTION__.Core.__X__;

public static partial class GraphQls
{
    public static class __RESOURCE__
    {
        public static class Queries
        {
            public static string Get__RESOURCE__ById
                => @"query Get__RESOURCE__ById($id: Long!) {
                      __RESOURCECAMEL__ById(id: $id) {
                        id,
                        name
                      }
                    }
                ";
        }

        public static class Mutations
        {
            public static string Create__RESOURCE__
                => @"mutation Create__RESOURCE__($create__RESOURCE__: __RESOURCE__Input!) {
                      create__RESOURCE__(__RESOURCECAMEL__: $create__RESOURCE__) {
                        id
                      }
                    }
                ";
        }
    }
}
