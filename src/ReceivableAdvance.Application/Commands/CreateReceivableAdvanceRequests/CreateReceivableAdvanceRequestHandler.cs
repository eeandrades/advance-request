using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.CreateReceivableAdvanceRequests;

public sealed class CreateReceivableAdvanceRequestHandler(
    IReceivableAdvanceRequestRepository repository, IReceivableAdvanceFeePolicy feePolicy) : ICreateReceivableAdvanceRequestHandler
{
    private async Task<Notification> ValidateAsync(CreateReceivableAdvanceRequestCommand command)
    {
        if (command.RequestAmount <= 0)
        {
            return new InvalidRequestAmount(command.RequestAmount);
        }

        ReceivableAdvanceRequest? pendingRequest = await repository.GetPendingByCreatorAsync(command.CreatorId);
        return pendingRequest is not null ? new ReceivableAdvanceRequestPendingAlreadyExists() : Notification.Success;
    }


    public async Task<NotificationResult<CreateReceivableAdvanceRequestResult>> ExecuteAsync(CreateReceivableAdvanceRequestCommand command)
    {
        Notification validation = await ValidateAsync(command);
        if (validation.IsInvalid)
            return NotificationResult<CreateReceivableAdvanceRequestResult>.Create(validation);

        ReceivableAdvanceRequest request = await ReceivableAdvanceRequest.CreatePending(
            command.CreatorId,
            command.RequestAmount,
            feePolicy);

        await repository.InsertAsync(request);

        CreateReceivableAdvanceRequestResult result = new(
            request.Id,
            request.RequestDate,
            request.NetValue);

        return NotificationResult<CreateReceivableAdvanceRequestResult>.Create(new ReceivableAdvanceRequestCreatedSuccess(), result);
    }
}