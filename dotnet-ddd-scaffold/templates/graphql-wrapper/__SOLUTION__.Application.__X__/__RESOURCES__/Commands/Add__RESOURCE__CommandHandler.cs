using MediatR;
using __SOLUTION__.Core.__X__;
using __SOLUTION__.Core.__X__.__RESOURCE__.Commands;
using __SOLUTION__.Core.__X__.__RESOURCE__.Extensions;
using __SOLUTION__.Infrastructure.__X__.Interfaces.ExternalServices;
using __SOLUTION__.Utilities.Result;
using System.Net;

namespace __SOLUTION__.Application.__X__.__RESOURCES__.Commands;

public sealed class Add__RESOURCE__CommandHandler(I__GQLID____RESOURCE__ApiExternalService __RESOURCECAMEL__ApiExternalService) : IRequestHandler<Add__RESOURCE__Command, Result<long>>
{
    private readonly I__GQLID____RESOURCE__ApiExternalService ___RESOURCECAMEL__ApiExternalService = __RESOURCECAMEL__ApiExternalService;

    public async Task<Result<long>> Handle(Add__RESOURCE__Command request, CancellationToken cancellationToken)
    {
        var (responseMessage, errorResponse, statusCode) = await ___RESOURCECAMEL__ApiExternalService.Create__RESOURCE__Async(request.ToCreate__RESOURCE__Variable()).ConfigureAwait(true);

        if (statusCode != HttpStatusCode.OK || responseMessage?.Data is null)
            return Errors.__RESOURCE__.Create__RESOURCE__Errors(errorResponse ?? statusCode.ToString());

        return responseMessage.Data.Create__RESOURCE__.Id;
    }
}
