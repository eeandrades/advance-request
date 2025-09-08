using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.FinishReceivableAdvanceRequests;
public interface IFinishReceivableAdvanceRequestHandler
{
    Task<NotificationResult<FinishReceivableAdvanceRequestResult>> ExecuteAsync(FinishReceivableAdvanceRequestCommand command);
}