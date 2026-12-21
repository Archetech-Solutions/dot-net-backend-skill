using Microsoft.Extensions.DependencyInjection;
using __SOLUTION__.Infrastructure.IdentityProvider.Sqlite.Configuration;
using __SOLUTION__.Infrastructure.IdentityProvider;

namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;

public static class ServiceCollectionExtensions
{
    public static void AddSqliteIdentityProviderServices(this IServiceCollection services)
    {
        services.AddIdentityProvider();
    }
    private static IServiceCollection AddIdentityProvider(this IServiceCollection services)
    {
        services.AddScoped<IIdentityProvider, SqliteIdentityProvider>();
        services.AddSingleton(SqliteIdentityProviderDbContextHelper.GetAppDbContext());

        return services;
    }
}

