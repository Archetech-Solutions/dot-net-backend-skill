#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
using __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;
using __SOLUTION__.Infrastructure.IdentityProvider.Sqlite.Configuration;

namespace __SOLUTION__.Integration.Tests.Infrastructure.IdentityProviders;

[TestClass]
[TestCategory("Integration")]
[TestCategory("SqliteIdentityProvider")]
public class IdentityProviderSqliteTests
{
    private const string ExistingUserEmail = "__ADMIN_EMAIL__";
    private const string NonExistingUserEmail = "none.none@example.com";

    private static SqliteIdentityProvider identityProvider;

    [ClassInitialize]
    public static void Initialize(TestContext context)
    {
        identityProvider = new SqliteIdentityProvider(SqliteIdentityProviderDbContextHelper.GetAppDbContext());
    }

    [TestMethod]
    public async Task GetUserByEmailAddressAsync_Should_ReturnUser()
    {
        var userResult = await identityProvider.GetUserByEmailAddressAsync(ExistingUserEmail);

        Assert.IsFalse(userResult.IsError);
        Assert.IsNotNull(userResult.Value.Roles);
    }

    [TestMethod]
    public async Task GetUserByEmailAddressAsync_Should_ReturnErrorIfUserDoesNotExist()
    {
        var userResult = await identityProvider.GetUserByEmailAddressAsync(NonExistingUserEmail);

        Assert.IsTrue(userResult.IsError);
    }

    [TestMethod]
    public async Task GetAllUsersAsync_Should_ReturnUsers()
    {
        var userResult = await identityProvider.GetAllUsersAsync();

        Assert.IsTrue(userResult.Value.Count > 0);
    }

    [TestMethod]
    public void GetRoles_Should_ReturnRoles()
    {
        var roles = identityProvider.GetRoles();

        Assert.IsTrue(roles.Value.Count > 1);
    }
}
