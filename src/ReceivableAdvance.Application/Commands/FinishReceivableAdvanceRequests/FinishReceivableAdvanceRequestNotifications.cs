using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.FinishReceivableAdvanceRequests;

public record ReceivableAdvanceRequestNotFound(Guid ReceivableAdvanceRequestId) : Notification($"Receivable advance request '{ReceivableAdvanceRequestId}' not found.", Levels.NotFound);
