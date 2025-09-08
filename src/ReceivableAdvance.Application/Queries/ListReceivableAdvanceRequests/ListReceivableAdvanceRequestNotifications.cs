using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Queries.ListReceivableAdvanceRequests;

public record ReceivableAdvanceRequestNotFound(Guid CreatorId) :
    Notification($"No advance requests found for this creator {CreatorId}", Levels.NotFound);




