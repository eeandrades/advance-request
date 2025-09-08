using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Commands.FinishReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Application.Commands;

public class FinishReceivableAdvanceRequestHandlerTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldApproveRequest_WhenRequestExists()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Guid requestId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Money requestValue = new(1000m);
        Money netValue = new(950m);
        DateTime requestDate = DateTime.UtcNow;
        RequestStatus status = RequestStatus.Pending;
        DateTime? finishDate = null;

        ReceivableAdvanceRequest request = new(
            requestId,
            creatorId,
            requestValue,
            netValue,
            requestDate,
            status,
            finishDate
        );

        ApproveReceivableAdvanceRequestCommand command = new(requestId);

        repositoryMock.Setup(r => r.GetByIdAsync(command.RequestId))
            .ReturnsAsync(request);

        FinishReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);

        // Act
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        repositoryMock.Verify(r => r.UpdateAsync(request), Times.Once);
        request.Status.Should().Be(RequestStatus.Approved);
        request.FinishDate.Should().NotBeNull();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldRejectRequest_WhenRequestExists()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Guid requestId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Money requestValue = new(1000m);
        Money netValue = new(950m);
        DateTime requestDate = DateTime.UtcNow;
        RequestStatus status = RequestStatus.Pending;
        DateTime? finishDate = null;

        ReceivableAdvanceRequest request = new(
            requestId,
            creatorId,
            requestValue,
            netValue,
            requestDate,
            status,
            finishDate
        );

        RejectReceivableAdvanceRequestCommand command = new(requestId);

        repositoryMock.Setup(r => r.GetByIdAsync(command.RequestId))
            .ReturnsAsync(request);

        FinishReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);

        // Act
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        repositoryMock.Verify(r => r.UpdateAsync(request), Times.Once);
        request.Status.Should().Be(RequestStatus.Rejected);
        request.FinishDate.Should().NotBeNull();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnNotFound_WhenRequestDoesNotExist()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Guid requestId = Guid.NewGuid();

        ApproveReceivableAdvanceRequestCommand approveCommand = new(requestId);
        RejectReceivableAdvanceRequestCommand rejectCommand = new(requestId);

        repositoryMock.Setup(r => r.GetByIdAsync(approveCommand.RequestId))
            .ReturnsAsync((ReceivableAdvanceRequest?)null);

        FinishReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);

        // Act
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> approveResult = await handler.ExecuteAsync(approveCommand);
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> rejectResult = await handler.ExecuteAsync(rejectCommand);

        // Assert
        approveResult.IsValid.Should().BeFalse();
        approveResult.Notification.Should().BeOfType<ReceivableAdvanceRequestNotFound>();
        rejectResult.IsValid.Should().BeFalse();
        rejectResult.Notification.Should().BeOfType<ReceivableAdvanceRequestNotFound>();
    }
    [Fact]
    public async Task ExecuteAsync_ShouldReturnAlreadyFinished_WhenApprovingAlreadyFinishedRequest()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Guid requestId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Money requestValue = new(1000m);
        Money netValue = new(950m);
        DateTime requestDate = DateTime.UtcNow;
        RequestStatus status = RequestStatus.Approved;
        DateTime finishDate = DateTime.UtcNow.AddDays(-1);

        ReceivableAdvanceRequest request = new(
            requestId,
            creatorId,
            requestValue,
            netValue,
            requestDate,
            status,
            finishDate
        );

        ApproveReceivableAdvanceRequestCommand command = new(requestId);

        repositoryMock.Setup(r => r.GetByIdAsync(command.RequestId))
            .ReturnsAsync(request);

        FinishReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);

        // Act
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<RequestAlreadyFinished>();
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<ReceivableAdvanceRequest>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnAlreadyFinished_WhenRejectingAlreadyFinishedRequest()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Guid requestId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Money requestValue = new(1000m);
        Money netValue = new(950m);
        DateTime requestDate = DateTime.UtcNow;
        RequestStatus status = RequestStatus.Rejected;
        DateTime finishDate = DateTime.UtcNow.AddDays(-1);

        ReceivableAdvanceRequest request = new(
            requestId,
            creatorId,
            requestValue,
            netValue,
            requestDate,
            status,
            finishDate
        );

        RejectReceivableAdvanceRequestCommand command = new(requestId);

        repositoryMock.Setup(r => r.GetByIdAsync(command.RequestId))
            .ReturnsAsync(request);

        FinishReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);

        // Act
        Common.Notifications.NotificationResult<FinishReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<RequestAlreadyFinished>();
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<ReceivableAdvanceRequest>()), Times.Never);
    }
}