using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.SimulateReceivableAdvanceRequests;

public sealed class SimulateReceivableAdvanceRequestHandler(
    IReceivableAdvanceFeePolicy feePolicy) : ISimulateReceivableAdvanceRequestHandler
{

    private static Notification Validate(SimulateReceivableAdvanceRequestCommand command)
    {
        return command.RequestAmount <= 0 ? new InvalidRequestAmount(command.RequestAmount) : Notification.Success;
    }

    public async Task<NotificationResult<SimulateReceivableAdvanceRequestResult>> ExecuteAsync(SimulateReceivableAdvanceRequestCommand command)
    {
        Notification validation = Validate(command);
        if (validation.IsInvalid)
            return NotificationResult<SimulateReceivableAdvanceRequestResult>.Create(validation);

        ReceivableAdvanceRequest request = await ReceivableAdvanceRequest.CreatePending(
            command.CreatorId,
            command.RequestAmount,
            feePolicy);

        SimulateReceivableAdvanceRequestResult result = new(
            request.RequestDate,
            request.NetValue);

        return NotificationResult<SimulateReceivableAdvanceRequestResult>.Create(new ReceivableAdvanceRequestSimulatedSuccess(), result);
    }
}