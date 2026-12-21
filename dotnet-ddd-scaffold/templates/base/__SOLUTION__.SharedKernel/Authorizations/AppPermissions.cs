using System.Collections.ObjectModel;

namespace __SOLUTION__.SharedKernel.Authorizations;

public static class AppPermissions
{
    private static readonly AppPermission[] _all = new AppPermission[]
    {
        new("View Hangfire", EntityAction.View, AppResource.Hangfire),
        new("View Users", EntityAction.View, AppResource.Users),
        new("Search Users", EntityAction.Search, AppResource.Users),
        new("Create Users", EntityAction.Create, AppResource.Users),
        new("Update Users", EntityAction.Update, AppResource.Users),
        new("Delete Users", EntityAction.Delete, AppResource.Users),
        new("Export Users", EntityAction.Export, AppResource.Users),
        new("View UserRoles", EntityAction.View, AppResource.UserRoles),
        new("Update UserRoles", EntityAction.Update, AppResource.UserRoles),
        new("View Roles", EntityAction.View, AppResource.Roles),
        new("Create Roles", EntityAction.Create, AppResource.Roles),
        new("Update Roles", EntityAction.Update, AppResource.Roles),
        new("Delete Roles", EntityAction.Delete, AppResource.Roles),
        new("View RoleClaims", EntityAction.View, AppResource.RoleClaims),
        new("Update RoleClaims", EntityAction.Update, AppResource.RoleClaims),
        new("View Tenants", EntityAction.View, AppResource.Tenants, IsRoot: true),
        new("Create Tenants", EntityAction.Create, AppResource.Tenants, IsRoot: true),
        new("Update Tenants", EntityAction.Update, AppResource.Tenants, IsRoot: true),
        new("Upgrade Tenant Subscription", EntityAction.UpgradeSubscription, AppResource.Tenants, IsRoot: true)
    };

    public static IReadOnlyList<AppPermission> All { get; } = new ReadOnlyCollection<AppPermission>(_all);
    public static IReadOnlyList<AppPermission> Root { get; } = new ReadOnlyCollection<AppPermission>(_all.Where(p => p.IsRoot).ToArray());
    public static IReadOnlyList<AppPermission> Admin { get; } = new ReadOnlyCollection<AppPermission>(_all.Where(p => !p.IsRoot).ToArray());
    public static IReadOnlyList<AppPermission> Basic { get; } = new ReadOnlyCollection<AppPermission>(_all.Where(p => p.IsBasic).ToArray());
}