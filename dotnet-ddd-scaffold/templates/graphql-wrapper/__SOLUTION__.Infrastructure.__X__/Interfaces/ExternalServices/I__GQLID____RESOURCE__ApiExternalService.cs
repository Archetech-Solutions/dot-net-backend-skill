using __SOLUTION__.Core.__X__.__RESOURCE__;
using __SOLUTION__.Core.__X__.__RESOURCE__.MutationVariables.Variables;
using __SOLUTION__.Core.__X__.__RESOURCE__.Records.Mutations;
using __SOLUTION__.Core.__X__.__RESOURCE__.Records.Queries;
using System.Net;

namespace __SOLUTION__.Infrastructure.__X__.Interfaces.ExternalServices;

// Every call returns (deserialized response, raw error body, status code); handlers turn that into Result<T>.
public interface I__GQLID____RESOURCE__ApiExternalService
{
    Task<(__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataByIdResponseRecord>? responseMessage, string? errorResponse, HttpStatusCode statusCode)> Get__RESOURCE__ByIdAsync(long id);

    Task<(__RESOURCE__ApiResponseRecord<__RESOURCE__ApiDataCreateResponseRecord>? responseMessage, string? errorResponse, HttpStatusCode statusCode)> Create__RESOURCE__Async(Create__RESOURCE__Variable create__RESOURCE__);
}
