using System.Runtime.Serialization;

namespace __SOLUTION__.Infrastructure.IdentityProvider.AzureAd;

[Serializable]
public sealed class GraphApiException : Exception
{
    public GraphApiException()
    {
    }

    public GraphApiException(string message)
        : base(message)
    {
    }

    public GraphApiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    // Without this constructor, deserialization will fail
    private GraphApiException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}
