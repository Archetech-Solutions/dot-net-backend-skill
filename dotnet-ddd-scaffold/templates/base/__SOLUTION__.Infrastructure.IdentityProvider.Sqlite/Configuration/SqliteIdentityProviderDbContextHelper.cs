namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite.Configuration;

public static class SqliteIdentityProviderDbContextHelper
{
    public static AppDbContext GetAppDbContext()
    {
        var ctx = new AppDbContext();
        AppDbContext.InitializeDatabase();
        AppDbContext.Seed();
        return ctx;
    }
}
