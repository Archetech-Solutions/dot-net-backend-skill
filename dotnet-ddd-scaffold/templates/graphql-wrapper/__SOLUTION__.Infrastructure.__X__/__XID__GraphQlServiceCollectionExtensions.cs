using Ardalis.GuardClauses;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using __SOLUTION__.Infrastructure.__X__.ExternalServices;
using __SOLUTION__.Infrastructure.__X__.Interfaces.ExternalServices;
using __SOLUTION__.Utilities.Config;
using System.Net.Http.Headers;
using System.Text;

namespace __SOLUTION__.Infrastructure.__X__;

public static class __XID__GraphQlServiceCollectionExtensions
{
    // One typed HttpClient per resource service; all share the same base address and headers.
    public static IServiceCollection Add__XID__GraphQlExternalServices(this IServiceCollection services)
    {
        // <scaffold:graphql-clients>
        return services;
    }

    private static void ConfigureGraphQlClient(IServiceProvider serviceProvider, HttpClient client)
    {
        var config = serviceProvider.GetService<IOptionsMonitor<__XID__Configuration>>()?.CurrentValue;
        Guard.Against.Null(config);

        client.BaseAddress = new Uri(Guard.Against.NullOrEmpty(config.BaseUrl));

        if (!string.IsNullOrEmpty(config.Username))
        {
            var authString = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{config.Username}:{config.Password}"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authString);
        }

        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
}
