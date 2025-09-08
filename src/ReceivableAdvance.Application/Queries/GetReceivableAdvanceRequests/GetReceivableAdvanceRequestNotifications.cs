using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;

public record ReceivableAdvanceRequestNotFound(Guid CreatorId) :
    Notification($"No advance requests found for this creator {CreatorId}", Levels.NotFound);




