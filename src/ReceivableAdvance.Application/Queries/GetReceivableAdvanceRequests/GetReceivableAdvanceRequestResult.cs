using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;

namespace ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;

public sealed record GetReceivableAdvanceRequestResult(
    Guid ReceivableAdvanceRequestId, 
    Guid CreatorId,
    decimal RequestAmount, 
    decimal NetAmount, 
    DateTime RequestDate, 
    RequestStatus Status, 
    DateTime ? FinishDate);