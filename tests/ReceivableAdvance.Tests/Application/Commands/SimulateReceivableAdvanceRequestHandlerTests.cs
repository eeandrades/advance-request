using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Commands.SimulateReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Application.Commands;

public class SimulateReceivableAdvanceRequestHandlerTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldSimulateRequest_WhenCommandIsValid()
    {
        // Arrange
        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        feePolicyMock.Setup(fp => fp.GetFeeFor(It.IsAny<ReceivableAdvanceFeePolicyArgs>()))
                     .ReturnsAsync(0.1m);
        SimulateReceivableAdvanceRequestHandler handler = new(feePolicyMock.Object);
        Guid creatorId = Guid.NewGuid();
        decimal amount = 1000m;
        SimulateReceivableAdvanceRequestCommand command = new(creatorId, amount);

        // Act
        Common.Notifications.NotificationResult<SimulateReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnErrorNotification_WhenCommandIsInvalid()
    {
        // Arrange
        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        feePolicyMock.Setup(fp => fp.GetFeeFor(It.IsAny<ReceivableAdvanceFeePolicyArgs>()))
                     .ReturnsAsync(0.2m);
        SimulateReceivableAdvanceRequestHandler handler = new(feePolicyMock.Object);
        Guid creatorId = Guid.Empty; // Invalid Guid
        decimal amount = -100m; // Invalid amount
        SimulateReceivableAdvanceRequestCommand command = new(creatorId, amount);

        // Act
        Common.Notifications.NotificationResult<SimulateReceivableAdvanceRequestResult> result = await handler.ExecuteAsync(command);

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<InvalidRequestAmount>();
    }
}