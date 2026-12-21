using MediatR;
using __SOLUTION__.Core.__X__;
using __SOLUTION__.Infrastructure.__X__.Interfaces.ExternalServices;
using __SOLUTION__.Utilities.Result;
using System.Net;

namespace __SOLUTION__.Application.__X__.__RESOURCES__.Queries;

public sealed class Get__RESOURCE__ByIdQueryHandler(I__GQLID____RESOURCE__ApiExternalService __RESOURCECAMEL__ApiExternalService) : IRequestHandler<Get__RESOURCE__ByIdQuery, Result<Get__RESOURCE__ByIdQueryResponse>>
{
    private readonly I__GQLID____RESOURCE__ApiExternalService ___RESOURCECAMEL__ApiExternalService = __RESOURCECAMEL__ApiExternalService;

    public async Task<Result<Get__RESOURCE__ByIdQueryResponse>> Handle(Get__RESOURCE__ByIdQuery request, CancellationToken cancellationToken)
    {
        var (responseMessage, _, statusCode) = await ___RESOURCECAMEL__ApiExternalService.Get__RESOURCE__ByIdAsync(request.Id).ConfigureAwait(true);

        if (statusCode != HttpStatusCode.OK || responseMessage?.Data?.__RESOURCE__ById is null)
            return Errors.__RESOURCE__.IdDoesNotExist(request.Id);

        return new Get__RESOURCE__ByIdQueryResponse
        {
            __RESOURCE__ = Mappings.__RESOURCE__.To__RESOURCE__Record(responseMessage.Data.__RESOURCE__ById)
        };
    }
}
