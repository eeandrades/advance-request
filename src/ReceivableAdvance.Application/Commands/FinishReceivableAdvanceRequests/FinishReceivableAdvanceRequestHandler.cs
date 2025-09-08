using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.FinishReceivableAdvanceRequests;
public sealed class FinishReceivableAdvanceRequestHandler(IReceivableAdvanceRequestRepository repository) : IFinishReceivableAdvanceRequestHandler
{
    public async Task<NotificationResult<FinishReceivableAdvanceRequestResult>> ExecuteAsync(FinishReceivableAdvanceRequestCommand command)
    {

        ReceivableAdvanceRequest? request = await repository.GetByIdAsync(command.RequestId);

        if (request is null)
        {
            return NotificationResult<FinishReceivableAdvanceRequestResult>.Create(new ReceivableAdvanceRequestNotFound(command.RequestId));
        }

        Notification finishNotification = command.Finish(request, DateTime.UtcNow);

        if (finishNotification.IsInvalid)
            return NotificationResult<FinishReceivableAdvanceRequestResult>.Create(finishNotification);

        await repository.UpdateAsync(request);

        FinishReceivableAdvanceRequestResult result = new(request.Status, request.FinishDate!.Value);

        return NotificationResult<FinishReceivableAdvanceRequestResult>.Create(finishNotification, result);
    }
}

public sealed record FinishReceivableAdvanceRequestResult(RequestStatus NewStatus, DateTime FinishDate);
