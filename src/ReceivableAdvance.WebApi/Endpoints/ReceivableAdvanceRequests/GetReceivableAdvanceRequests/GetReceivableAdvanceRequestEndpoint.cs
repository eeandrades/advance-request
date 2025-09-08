using Microsoft.AspNetCore.Mvc;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;
using ReceivableAdvance.WebApi.Common.Notifications;

namespace ReceivableAdvance.WebApi.Endpoints.ReceivableAdvanceRequests.GetReceivableAdvanceRequests;

public static class GetReceivableAdvanceRequestEndpoint
{

    public sealed record Response(
        Guid ReceivableAdvanceRequestId,
        Guid CreatorId,
        decimal RequestAmount,
        decimal NetAmount,
        DateTime RequestDate,
        RequestStatus Status,
        DateTime? FinishDate)
    {
        public static implicit operator Response(GetReceivableAdvanceRequestResult result) => new(
            result.ReceivableAdvanceRequestId,
            result.CreatorId,
            result.RequestAmount,
            result.NetAmount,
            result.RequestDate,
            result.Status,
            result.FinishDate);
    }

    private static async Task<IResult> ExecuteAsync([FromRoute] Guid requestId, [FromServices] IGetReceivableAdvanceRequestHandler handler)
    {
        ReceivableAdvance.Common.Notifications.NotificationResult<GetReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(new(requestId));

        return result.MapMinimalApiResult(value => value ?? default);
    }

    public static RouteGroupBuilder MapGetReceivableAdvanceRequestEndpoint(this RouteGroupBuilder group)
    {
        group
            .MapGet("/{requestId}", ExecuteAsync)
            .WithDescription("Get a receivable advance request by Id")
            .Produces<Response>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();
        return group;
    }
}
