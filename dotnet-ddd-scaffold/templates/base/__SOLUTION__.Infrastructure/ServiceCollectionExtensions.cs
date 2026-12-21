using Microsoft.Extensions.DependencyInjection;
using __SOLUTION__.Infrastructure.Data;
using __SOLUTION__.Infrastructure.Data.Interfaces;
using __SOLUTION__.Infrastructure.Data.Repositories;
using __SOLUTION__.Infrastructure.FakeExternal;
using __SOLUTION__.SharedKernel;
using __SOLUTION__.SharedKernel.Interfaces;

namespace __SOLUTION__.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddDbContext()
            .AddDataRepositories()
            .AddDomainEventDispatcher()
            .AddExternalServices();
    }

    private static IServiceCollection AddDbContext(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>();
        return services;
    }

    private static IServiceCollection AddDataRepositories(this IServiceCollection services)
    {
        //Add Generic Repositories
        services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        //Custom Repository View / StoreProc Here
        services.AddScoped<IAuditLogEntryRepository, AuditLogEntryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }

    private static IServiceCollection AddDomainEventDispatcher(this IServiceCollection services)
    {
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }

    private static IServiceCollection AddExternalServices(this IServiceCollection services)
    {
        services.AddHttpClient<FakeExternalService>();
        // <scaffold:external-services>
        return services;
    }
}
