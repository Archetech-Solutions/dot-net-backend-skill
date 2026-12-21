using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using __SOLUTION__.SharedKernel.IntegrationEventBase.Bus;
using __SOLUTION__.Utilities.Config;

namespace __SOLUTION__.Infrastructure.Events.RabbitMQ;

public static class RabbitMqServiceCollectionExtensions
{
    public static void AddRabbitMQInfrastructureServices(this IServiceCollection services)
    {
        services.AddRabbitMQ();
    }

    private static IServiceCollection AddRabbitMQ(this IServiceCollection services)
    {
        services.AddTransient<IEventBus, RabbitMqBus>(sp =>
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            return new RabbitMqBus(sp.GetService<IMediator>(), scopeFactory, sp.GetRequiredService<IOptionsMonitor<RabbitMQConfiguration>>(), sp.GetService<ILogger<RabbitMqBus>>());
        });
        return services;
    }
}
