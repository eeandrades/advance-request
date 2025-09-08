using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;

public record ReceivableAdvanceRequestNotFound(Guid creatorId) :
    Notification($"No advance requests found for this creator {creatorId}", Levels.NotFound);




