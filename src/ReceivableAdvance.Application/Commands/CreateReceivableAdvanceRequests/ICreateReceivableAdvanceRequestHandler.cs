using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.CreateReceivableAdvanceRequests;
public interface ICreateReceivableAdvanceRequestHandler
{
    Task<NotificationResult<CreateReceivableAdvanceRequestResult>> ExecuteAsync(CreateReceivableAdvanceRequestCommand command);
}