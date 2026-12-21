using System.Text.Json;

namespace __SOLUTION__.SharedKernel.Options;

public static class JsonOptions
{
    public static JsonSerializerOptions GetJsonSerializerOptions => new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };
}