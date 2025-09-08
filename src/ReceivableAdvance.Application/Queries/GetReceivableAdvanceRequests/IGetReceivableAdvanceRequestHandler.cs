using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;
public interface IGetReceivableAdvanceRequestHandler
{
    Task<NotificationResult<GetReceivableAdvanceRequestResult>> ExecuteAsync(GetReceivableAdvanceRequestQuery query);
}