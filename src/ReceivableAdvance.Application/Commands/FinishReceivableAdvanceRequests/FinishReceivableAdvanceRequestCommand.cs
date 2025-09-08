using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Common.Notifications;

namespace ReceivableAdvance.Application.Commands.FinishReceivableAdvanceRequests;
public abstract record FinishReceivableAdvanceRequestCommand(Guid RequestId)
{
    public abstract Notification Finish(ReceivableAdvanceRequest request, DateTime finishDate);
}
