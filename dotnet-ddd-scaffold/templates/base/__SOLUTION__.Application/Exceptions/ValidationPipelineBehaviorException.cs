using System.Runtime.Serialization;

namespace __SOLUTION__.Application.Exceptions;

[Serializable]
public sealed class ValidationPipelineBehaviorException : Exception, ISerializable
{
    public ValidationPipelineBehaviorException()
        : base("Validation Exception")
    {
    }

    public ValidationPipelineBehaviorException(string message)
        : base(message)
    {
    }

    public ValidationPipelineBehaviorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    // Without this constructor, deserialization will fail
    private ValidationPipelineBehaviorException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}
