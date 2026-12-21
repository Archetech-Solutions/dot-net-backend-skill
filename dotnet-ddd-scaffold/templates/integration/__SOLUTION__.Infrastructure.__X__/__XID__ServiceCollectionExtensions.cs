using Microsoft.Extensions.DependencyInjection;
using __SOLUTION__.Infrastructure.__X__.Data;
using __SOLUTION__.Infrastructure.__X__.Data.Interfaces;
using __SOLUTION__.Infrastructure.__X__.Data.Repositories;
using __SOLUTION__.Infrastructure.FakeExternal;
using __SOLUTION__.SharedKernel;
using __SOLUTION__.SharedKernel.Interfaces;
using __SOLUTION__.SharedKernel.Interfaces.Repositories;

namespace __SOLUTION__.Infrastructure.__X__;

public static class __XID__ServiceCollectionExtensions
{
    public static void Add__XID__InfrastructureServices(this IServiceCollection services)
    {
        services.Add__XID__DbContext()
            .Add__XID__DataRepositories()
            .Add__XID__DomainEventDispatcher()
            .Add__XID__ExternalServices();
    }

    private static IServiceCollection Add__XID__DbContext(this IServiceCollection services)
    {
        services.AddDbContext<__XID__DbContext>();
        return services;
    }

    private static IServiceCollection Add__XID__DataRepositories(this IServiceCollection services)
    {
        //Add Generic Repositories
        services.AddScoped(typeof(IReadRepository<>), typeof(Ef__XID__Repository<>));
        services.AddScoped(typeof(IRepository<>), typeof(Ef__XID__Repository<>));
        services.AddScoped(typeof(I__XID__ReadRepository<>), typeof(Ef__XID__Repository<>));
        services.AddScoped(typeof(I__XID__Repository<>), typeof(Ef__XID__Repository<>));

        //Custom Repository View / StoreProc Here
        services.AddScoped<IAuditLogEntryRepository, AuditLogEntryRepository>();

        return services;
    }

    private static IServiceCollection Add__XID__DomainEventDispatcher(this IServiceCollection services)
    {
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }

    private static IServiceCollection Add__XID__ExternalServices(this IServiceCollection services)
    {
        services.AddHttpClient<FakeExternalService>();
        // <scaffold:external-services>
        return services;
    }
}
