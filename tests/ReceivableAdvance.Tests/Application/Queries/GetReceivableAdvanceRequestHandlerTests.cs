using AutoFixture;
using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Application.Queries;

public class GetReceivableAdvanceRequestHandlerTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public async Task ExecuteAsync_ShouldReturnSuccessResult_WhenRequestExists()
    {
        // Arrange
        Guid requestId = Guid.NewGuid();
        ReceivableAdvanceRequest receivableAdvanceRequest = new(
            id: requestId,
            creatorId: Guid.NewGuid(),
            requestValue: new(1000),
            netValue: new(950),
            requestDate: DateTime.UtcNow,
            status: RequestStatus.Approved,
            finishDate: DateTime.UtcNow.AddDays(1));


        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        repositoryMock.Setup(x => x.GetByIdAsync(requestId))
            .ReturnsAsync(receivableAdvanceRequest);

        GetReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);
        GetReceivableAdvanceRequestQuery query = new(requestId);

        // Act
        Common.Notifications.NotificationResult<GetReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(query);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ReceivableAdvanceRequestId.Should().Be(requestId);
        result.Value.RequestAmount.Should().Be(receivableAdvanceRequest.RequestValue.Amount);
        result.Value.NetAmount.Should().Be(receivableAdvanceRequest.NetValue.Amount);
        result.Value.RequestDate.Should().Be(receivableAdvanceRequest.RequestDate);
        result.Value.Status.Should().Be(receivableAdvanceRequest.Status);
        result.Value.FinishDate.Should().Be(receivableAdvanceRequest.FinishDate);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnNotFoundResult_WhenRequestDoesNotExist()
    {
        // Arrange
        Guid requestId = Guid.NewGuid();
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        repositoryMock.Setup(x => x.GetByIdAsync(requestId))
            .ReturnsAsync((ReceivableAdvanceRequest?)null);

        GetReceivableAdvanceRequestHandler handler = new(repositoryMock.Object);
        GetReceivableAdvanceRequestQuery query = new(requestId);

        // Act
        Common.Notifications.NotificationResult<GetReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<ReceivableAdvanceRequestNotFound>();
    }
}
