using Ardalis.GuardClauses;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using __SOLUTION__.Core.__X__;
using __SOLUTION__.Core.__X__.Commands;
using __SOLUTION__.Core.__X__.__RESOURCE__;
using __SOLUTION__.Core.__X__.__RESOURCE__.MutationVariables;
using __SOLUTION__.Core.__X__.__RESOURCE__.MutationVariables.Variables;
using __SOLUTION__.Core.__X__.__RESOURCE__.QueryVariables;
using __SOLUTION__.Core.__X__.__RESOURCE__.Records.Mutations;
using __SOLUTION__.Core.__X__.__RESOURCE__.Records.Queries;
using __SOLUTION__.Infrastructure.__X__.Interfaces.ExternalServices;
using __SOLUTION__.SharedKernel.Enums;
using __SOLUTION__.SharedKernel.Extensions;
using __SOLUTION__.SharedKernel.Options;
using __SOLUTION__.Utilities.Config;
using System.Net;
using System.Text.Json;
using System.Web;

namespace __SOLUTION__.Infrastructure.__X__.ExternalServices;

public class __GQLID____RESOURCE__ApiExternalService(HttpClient httpClient, IOptionsMonitor<__XID__Configuration> configuration, ILogger<__GQLID____RESOURCE__ApiExternalService> logger) : I__GQLID____RESOURCE__ApiExternalService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<__GQLID____RESOURCE__ApiExternalService> _logger = logger;
    private readonly __XID__Configuration _configuration = configuration.CurrentValue;

    // Queries: GET with ?query=...&variables=...
    public async Task<(__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataByIdResponseRecord>? responseMessage, string? errorResponse, HttpStatusCode statusCode)> Get__RESOURCE__ByIdAsync(long id)
    {
        Guard.Against.Null(_httpClient.BaseAddress);
        var url = Guard.Against.NullOrEmpty(_configuration.GraphQlEndpoint);

        var query = Compact(GraphQls.__RESOURCE__.Queries.Get__RESOURCE__ById);
        var variables = JsonSerializer.Serialize(Get__RESOURCE__ByIdQueryVariable.Create(id), JsonOptions.GetJsonSerializerOptions);

        var queryString = HttpUtility.ParseQueryString(string.Empty);
        queryString["query"] = query;
        queryString["variables"] = variables;

        var builder = new UriBuilder(new Uri(_httpClient.BaseAddress, url))
        {
            Query = queryString.ToString()
        };

        var response = await _httpClient.GetResponseWithErrorResponseMessageFromHttpCall(builder.Uri.ToString(), HttpVerbTypes.Get, _logger)
            .ConfigureAwait(true);

        if (response.statusCode != HttpStatusCode.OK && response.SuccessMessage is null)
            return (null, response.errorMessage, response.statusCode);

        return (JsonSerializer.Deserialize<__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataByIdResponseRecord>>(response.SuccessMessage!, JsonOptions.GetJsonSerializerOptions), null, response.statusCode);
    }

    // Mutations: POST a GraphQlCommand<TVariables> body
    public async Task<(__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataCreateResponseRecord>? responseMessage, string? errorResponse, HttpStatusCode statusCode)> Create__RESOURCE__Async(Create__RESOURCE__Variable create__RESOURCE__)
    {
        var url = Guard.Against.NullOrEmpty(_configuration.GraphQlEndpoint);

        var query = Compact(GraphQls.__RESOURCE__.Mutations.Create__RESOURCE__);
        var variables = new Create__RESOURCE__MutationVariable
        {
            Create__RESOURCE__ = create__RESOURCE__
        };

        var requestBody = JsonSerializer.Serialize(GraphQlCommand<Create__RESOURCE__MutationVariable>.Create(query, variables), JsonOptions.GetJsonSerializerOptions);

        var response = await _httpClient.GetResponseWithErrorResponseMessageFromHttpCall(url, HttpVerbTypes.Post, _logger, requestBody)
            .ConfigureAwait(true);

        if (response.statusCode != HttpStatusCode.OK && string.IsNullOrEmpty(response.SuccessMessage))
            return (null, response.errorMessage, response.statusCode);

        return (JsonSerializer.Deserialize<__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataCreateResponseRecord>>(response.SuccessMessage!, JsonOptions.GetJsonSerializerOptions), null, response.statusCode);
    }

    // Collapse the verbatim query to one line before sending it.
    private static string Compact(string graphQl)
        => string.Join(" ", graphQl
            .Split(['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s)));
}
