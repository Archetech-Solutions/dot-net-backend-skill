using Ardalis.GuardClauses;
using Azure.Identity;
using Microsoft.Graph.Models;
using Microsoft.Graph;
using __SOLUTION__.Infrastructure.IdentityProvider.AzureAd.Configuration;

namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd;

public class GraphApiHelper
{
    private readonly string _tenantId;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string _appPrincipleId;
    private readonly List<AppRole> _appRoles;

    private readonly GraphServiceClient _graphClient;
    private readonly string[] _scopes = { "https://graph.microsoft.com/.default" };

    private Application? application;

    public Application Application
    {
        get
        {
            return application ??= GetApplicationAsync().GetAwaiter().GetResult();
        }
        set { application = value; }
    }

    private async Task<Application> GetApplicationAsync()
    {
        var applications = await _graphClient.Applications.GetAsync(config =>
                config.QueryParameters.Filter = $"appId eq '{_clientId}'");
        if (applications?.Value?.FirstOrDefault() == null)
            throw new GraphApiException($"Application with Client Id '{_clientId}' not found.");

        return applications.Value.First();
    }

    public GraphApiHelper(AzureAdIdentityProviderSettings settings)
    {
        _tenantId = settings.AzureTenantId;
        _clientId = settings.AppClientId;
        _clientSecret = settings.AppClientSecret;
        _appPrincipleId = settings.AppPrincipleId;
        _appRoles = new List<AppRole>();
        _graphClient = GetGraphServiceClient();
    }

    public List<AppRole> AppRoles
    {
        get
        {
            if (_appRoles.Count == 0)
                _appRoles.AddRange(GetApplicationRoles());

            return _appRoles;
        }
    }

    public async Task<string> GetApplicationPrincipleIdAsync()
    {
        var applications = await _graphClient.ServicePrincipals
                                        .GetAsync(config =>
                                         config.QueryParameters.Filter = $"appId eq '{_clientId}'");

        var app = applications?.Value?.FirstOrDefault();

        if (app == null || app.Id == null)
            throw new GraphApiException($"Could not find Service Principle for app with Client ID of '{_clientId}'");

        return app.Id;
    }

    public List<AppRole> GetApplicationRoles()
    {
        var roles = Application.AppRoles;

        if (roles == null)
            throw new GraphApiException();
        else
            return roles;
    }
    public AppRole GetAppRole(string roleValue)
    {
        if (Application.AppRoles == null)
            throw new GraphApiException("Application has no roles defined");

        var role = Application.AppRoles.Find(x => x.Value == roleValue);

        if (role == null)
            throw new GraphApiException($"Application does not have a role '{roleValue}'");

        return role;
    }

    public async Task<List<AppRole>> GetAppRolesForUserAsync(string userId)
    {
        Guard.Against.Null(userId);

        var result = new List<AppRole>();
        var assignments = await GetAppRoleAssignmentsForUserAsync(userId);

        assignments.ForEach(x =>
        {
            var role = AppRoles.Find(r => r.Id == x.AppRoleId);
            if (role != null)
                result.Add(role);
        });

        return result;
    }
    public async Task<string> AddRoleForUserAsync(string userId, string roleValue)
    {
        var role = GetAppRole(roleValue);
        var appRoleAssignment = new AppRoleAssignment
        {
            PrincipalId = new Guid(userId),
            ResourceId = new Guid(_appPrincipleId),
            AppRoleId = role.Id
        };
        await _graphClient.ServicePrincipals[_appPrincipleId]
                          .AppRoleAssignments
                          .PostAsync(appRoleAssignment);

        return userId;
    }
    public async Task RemoveRoleForUserAsync(string roleAssignmentId)
    {
        await _graphClient.ServicePrincipals[_appPrincipleId]
                                  .AppRoleAssignments[roleAssignmentId]
                                  .DeleteAsync();
    }

    public async Task<List<AppRoleAssignment>> GetAppRoleAssignmentsForAllUsersAsync()
    {
        var appRoleAssignments = await _graphClient.ServicePrincipals[_appPrincipleId]
                                                 .AppRoleAssignedTo
                                                 .GetAsync();

        Guard.Against.Null(appRoleAssignments);

        List<AppRoleAssignment> assignments = new();

        var pageIterator = PageIterator<AppRoleAssignment, AppRoleAssignmentCollectionResponse>
                            .CreatePageIterator(
                                _graphClient,
                                appRoleAssignments,
                                // Callback executed for each item in
                                // the collection
                                (m) =>
                                {
                                    assignments.Add(m);
                                    return true;
                                },
                                // Used to configure subsequent page
                                // requests
                                (req) => req
                            );

        await pageIterator.IterateAsync();

        if (assignments == null)
            return new List<AppRoleAssignment>();

        return assignments.Where(x => x.ResourceId.ToString() == _appPrincipleId).ToList();
    }
    public async Task<List<AppRoleAssignment>> GetAppRoleAssignmentsForUserAsync(string userId)
    {
        var appRoleAssignments = await _graphClient.Users[userId]
                                                 .AppRoleAssignments
                                                 .GetAsync();

        var assignments = appRoleAssignments?.Value;

        if (assignments == null)
            return new List<AppRoleAssignment>();

        return assignments.Where(x => x.ResourceId.ToString() == _appPrincipleId).ToList();
    }

    public async Task<User?> GetUserAsync(string userEmailAddress)
    {
        var users = await _graphClient.Users.GetAsync(config =>
             config.QueryParameters.Filter = $"userPrincipalName eq '{userEmailAddress.ToLower()}'");
        var user = users?.Value?.FirstOrDefault();

        return user;
    }
    public async Task<List<User>> GetListOfUsersAsync(List<string> userIds)
    {
        var result = new List<User>();

        for (int i = 0; i < userIds.Count; i += 10)
        {
            List<string> batch = userIds.GetRange(i, Math.Min(10, userIds.Count - i));

            var filterList = string.Join(",", batch.Select(x => $"'{x}'"));

            var users = await _graphClient.Users.GetAsync(config =>
                config.QueryParameters.Filter = $"id in ({filterList})");

            Guard.Against.Null(users?.Value);

            result.AddRange(users.Value);
        }

        return result;
    }

    private GraphServiceClient GetGraphServiceClient()
    {
        ClientSecretCredential clientSecretCredential = new(_tenantId, _clientId, _clientSecret);
        return new GraphServiceClient(clientSecretCredential, _scopes);
    }
}