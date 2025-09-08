using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.ListReceivableAdvanceRequests;
public interface IListReceivableAdvanceRequestHandler
{
    Task<NotificationResult<IEnumerable<ListReceivableAdvanceRequestResult>>> ExecuteAsync(ListReceivableAdvanceRequestQuery query);
}