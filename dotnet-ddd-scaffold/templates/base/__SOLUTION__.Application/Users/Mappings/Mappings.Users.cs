using Ardalis.GuardClauses;
using __SOLUTION__.Application.Users;
using __SOLUTION__.Infrastructure.Data.Models.Users;

namespace __SOLUTION__.Application;

public static partial class Mappings
{
    public static class Users
    {
        public static List<UserRecord> ConvertToUserRecord(List<UserIncludeRole> data)
        {
            Guard.Against.Null(data);

            var userGroups = data.GroupBy(x => x.Id).ToList();

            var result = new List<UserRecord>();

            userGroups.ForEach(userGroup =>
            {
                var userData = userGroup.First();


                var roles = userGroup.GroupBy(x => new { x.RoleId, x.RoleName, x.RoleValue })
                    .Where(x => x.Key.RoleId is not null)
                    .Select(x =>
                    {
                        Guard.Against.Null(x.Key.RoleId);
                        Guard.Against.Null(x.Key.RoleName);
                        Guard.Against.Null(x.Key.RoleValue);
                        return new UserRoleRecord((long)x.Key.RoleId, x.Key.RoleName, x.Key.RoleValue);
                    })
                    .ToList();

                var userRecord = new UserRecord(userData.Id, userData.DisplayName, userData.EmailAddress, roles, userData.CreatedBy, userData.CreatedOn, userData.ModifiedBy, userData.ModifiedOn);

                result.Add(userRecord);
            });


            return result;

        }
    }
}
