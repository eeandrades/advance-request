using AutoFixture;
using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Commands.CreateReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Application.Commands;

public class CreateReceivableAdvanceRequestHandlerTests
{
    private readonly Fixture _fixture = new();
    [Fact]
    public async Task ExecuteAsync_ShouldCreateRequest_WhenCommandIsValid()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        feePolicyMock.Setup(fp => fp.GetFeeFor(It.IsAny<ReceivableAdvanceFeePolicyArgs>()))
                     .ReturnsAsync(0.1m);

        CreateReceivableAdvanceRequestHandler handler = new(repositoryMock.Object, feePolicyMock.Object);

        Guid creatorId = Guid.NewGuid();
        decimal amount = 1000m;
        CreateReceivableAdvanceRequestCommand command = new(creatorId, amount);

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<ReceivableAdvanceRequest>()));

        // Act
        Common.Notifications.NotificationResult<CreateReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        repositoryMock.Verify(r => r.InsertAsync(It.IsAny<ReceivableAdvanceRequest>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnInvalidRequestAmountNotification_WhenAmountIsInvalid()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();
        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        CreateReceivableAdvanceRequestHandler handler = new(repositoryMock.Object, feePolicyMock.Object);

        Guid creatorId = Guid.NewGuid();
        decimal invalidAmount = -500m; // Invalid amount
        CreateReceivableAdvanceRequestCommand command = new(creatorId, invalidAmount);

        // Act
        Common.Notifications.NotificationResult<CreateReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<InvalidRequestAmount>();
    }
    [Fact]
    public async Task ExecuteAsync_ShouldReturnAlreadyExistsNotification_WhenReceivableAdvanceRequestPendingAlreadyExists()
    {
        // Arrange
        Mock<IReceivableAdvanceRequestRepository> repositoryMock = new();

        // Simulate that a request already exists for this creatorId and amount
        repositoryMock
            .Setup(r => r.GetPendingByCreatorAsync(It.IsAny<Guid>()))
            .ReturnsAsync(_fixture.Create<ReceivableAdvanceRequest>());

        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        CreateReceivableAdvanceRequestHandler handler = new(repositoryMock.Object, feePolicyMock.Object);

        Guid creatorId = Guid.NewGuid();
        decimal amount = 1000m;
        CreateReceivableAdvanceRequestCommand command = new(creatorId, amount);

        // Act
        Common.Notifications.NotificationResult<CreateReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<ReceivableAdvanceRequestPendingAlreadyExists>();
    }
}