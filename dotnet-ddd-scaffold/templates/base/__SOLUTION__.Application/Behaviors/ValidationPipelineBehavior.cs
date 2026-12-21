using FluentValidation;
using MediatR;
using __SOLUTION__.Application.Exceptions;
using __SOLUTION__.Utilities.Result;

namespace __SOLUTION__.Application.Behaviors;

public sealed class ValidationPipelineBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var failures = validators
                        .Select(x => x.Validate(context))
                        .SelectMany(x => x.Errors)
                        .Where(x => x != null)
                        .ToList();

        if (failures.Any())
        {
            List<Error> errors = new() { Error.Validation(code: $"{request.GetType().Name}.Validation", description: $"{request.GetType().Name} failed validation") };

            errors.AddRange(failures.Select(x => Error.Validation($"{x.ErrorCode}", x.ErrorMessage)));
            var responseType = typeof(TResponse); // Should be Result<T>

            if (responseType.IsGenericType)
            {
                var factoryMethod = responseType.GetMethod("From"); // This will be the static factory method on Result<T>

                if (factoryMethod is null)
                    throw new ValidationPipelineBehaviorException("TRequest must be of type Result<T> and must have a Method 'From'.");

                var result = factoryMethod.Invoke(null, new object[] { errors, }); // This will invoke Result.From(errors)

                if (result is null)
                    throw new ValidationPipelineBehaviorException("'From' method on TRequest returned null");

                return (TResponse)result;
            }
            else
            {
                throw new ValidationPipelineBehaviorException($"TRequest for ValidationPipelineBehavior must be Generic and of type Result<T>. Type of TRequest is {responseType}");
            }
        }
        return await next();
    }
}
