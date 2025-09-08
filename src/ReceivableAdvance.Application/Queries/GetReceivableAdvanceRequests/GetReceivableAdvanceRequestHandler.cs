using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;

public sealed class GetReceivableAdvanceRequestHandler(
    IReceivableAdvanceRequestRepository repository) : IGetReceivableAdvanceRequestHandler
{
    public async Task<Result<GetReceivableAdvanceRequestResult>> ExecuteAsync(GetReceivableAdvanceRequestQuery query)
    {

        var r = await repository.GetByIdAsync(query.ReceivableAdvanceRequestId);

        if (r is null)
        {
            return Result<GetReceivableAdvanceRequestResult>.Create(new ReceivableAdvanceRequestNotFound(query.ReceivableAdvanceRequestId));
        }

        var result = new GetReceivableAdvanceRequestResult(
            ReceivableAdvanceRequestId: r.Id,
            CreatorId: r.CreatorId,
            RequestAmount: r.RequestValue.Amount,
            NetAmount: r.NetValue.Amount,
            RequestDate: r.RequestDate,
            Status: r.Status,
            FinishDate: r.FinishDate
        );

        return Result<GetReceivableAdvanceRequestResult>.Create(Notification.Success, result);
    }
}