using Microsoft.Extensions.Logging;
using __SOLUTION__.SharedKernel.Enums;
using System.Net;
using System.Text;

namespace __SOLUTION__.SharedKernel.Extensions;

public static class HttpClientExtension
{
    public static async Task<string> GetResponseFromHttpCall(this HttpClient httpClient, string url, HttpVerbTypes httpVerb, ILogger logger, string? content = null)
    {
        using var httpResponse =

            httpVerb switch
            {
                HttpVerbTypes.Get => await httpClient.GetAsync(url),
                HttpVerbTypes.Post => string.IsNullOrEmpty(content)
                    ? await httpClient.PostAsync(url, null)
                    : await httpClient.PostAsync(url, new StringContent(content, Encoding.UTF8, "application/json")),
                _ => throw new ArgumentOutOfRangeException(nameof(httpVerb), httpVerb, null)
            };

        if (httpResponse.IsSuccessStatusCode) return await httpResponse.Content.ReadAsStringAsync();
        logger.LogError($"Error while creating API call for URL - {url} - {httpResponse.StatusCode} - {httpResponse?.ReasonPhrase}");
        return string.Empty;
    }

    public static async Task<(string? SuccessMessage, string? errorMessage, HttpStatusCode statusCode)> GetResponseWithErrorResponseMessageFromHttpCall(this HttpClient httpClient, string url, HttpVerbTypes httpVerb, ILogger logger, string? content = null)
    {
        using var httpResponse =

            httpVerb switch
            {
                HttpVerbTypes.Get => await httpClient.GetAsync(url),
                HttpVerbTypes.Post => string.IsNullOrEmpty(content)
                    ? await httpClient.PostAsync(url, null)
                    : await httpClient.PostAsync(url, new StringContent(content, Encoding.UTF8, "application/json")),
                _ => throw new ArgumentOutOfRangeException(nameof(httpVerb), httpVerb, null)
            };

        if (httpResponse.IsSuccessStatusCode) return (await httpResponse.Content.ReadAsStringAsync(), string.Empty, httpResponse.StatusCode);
        
        logger.LogError($"Error while creating API call for URL - {url} - {httpResponse.StatusCode} - {httpResponse?.ReasonPhrase}");
        
        return (string.Empty, await httpResponse.Content.ReadAsStringAsync(), httpResponse.StatusCode);
    }
}