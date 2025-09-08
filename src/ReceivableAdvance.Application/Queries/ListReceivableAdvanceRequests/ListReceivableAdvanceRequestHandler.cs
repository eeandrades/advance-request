using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.ListReceivableAdvanceRequests;

public sealed class ListReceivableAdvanceRequestHandler(
    IReceivableAdvanceRequestRepository repository) : IListReceivableAdvanceRequestHandler
{
    public async Task<NotificationResult<IEnumerable<ListReceivableAdvanceRequestResult>>> ExecuteAsync(ListReceivableAdvanceRequestQuery query)
    {

        IEnumerable<ReceivableAdvanceRequest> requests = await repository.ListByCreatorIdAsync(query.CreatorId);

        if (!requests.Any())
        {
            return NotificationResult<IEnumerable<ListReceivableAdvanceRequestResult>>.Create(new ReceivableAdvanceRequestNotFound(query.CreatorId));
        }

        IEnumerable<ListReceivableAdvanceRequestResult> result = requests.Select(r => new ListReceivableAdvanceRequestResult(
            ReceivableAdvanceRequestId: r.Id,
            RequestAmount: r.RequestValue.Amount,
            NetAmount: r.NetValue.Amount,
            RequestDate: r.RequestDate,
            Status: r.Status,
            FinishDate: r.FinishDate
        ));

        return NotificationResult<IEnumerable<ListReceivableAdvanceRequestResult>>.Create(Notification.Success, result);
    }
}