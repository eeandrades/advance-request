using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;
public interface IGetReceivableAdvanceRequestHandler
{
    Task<Result<GetReceivableAdvanceRequestResult>> ExecuteAsync(GetReceivableAdvanceRequestQuery query);
}