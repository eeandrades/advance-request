using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.SimulateReceivableAdvanceRequests;

public record ReceivableAdvanceRequestSimulatedSuccess() :
    Notification("Advance request simulated successfully", Levels.Success);

public record InvalidRequestAmount(decimal Amount) :
    Notification($"The requested amount must be greater than zero. {Amount}", Levels.BusinessError);



