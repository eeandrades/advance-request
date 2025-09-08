using AutoFixture;
using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Aggregates;

public class ReceivableAdvanceRequestTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public async Task CreatePending_ShouldSetStatusToPending_AndCalculateNetValue()
    {
        // Arrange
        Guid creatorId = _fixture.Create<Guid>();
        Money requestValue = new(_fixture.Create<decimal>());
        Percentage fee = Percentage.FromPercent(1);
        Mock<IReceivableAdvanceFeePolicy> feePolicyMock = new();
        feePolicyMock
            .Setup(x => x.GetFeeFor(It.IsAny<ReceivableAdvanceFeePolicyArgs>()))
            .ReturnsAsync(fee);
        var expectedNetValue = new Money(requestValue * (1M - fee));   

        // Act
        ReceivableAdvanceRequest request = await ReceivableAdvanceRequest.CreatePending(creatorId, requestValue, feePolicyMock.Object);

        // Assert
        request.CreatorId.Should().Be(creatorId);
        request.RequestValue.Should().Be(requestValue);
        request.Status.Should().Be(RequestStatus.Pending);
        request.NetValue.Should().Be(expectedNetValue);
        request.FinishDate.Should().BeNull();
    }

    [Fact]
    public void Approve_ShouldSetStatusToApproved_AndSetFinishDate()
    {
        // Arrange
        DateTime approveDate = _fixture.Create<DateTime>();
        ReceivableAdvanceRequest request = new(
            _fixture.Create<Guid>(),
            _fixture.Create<Guid>(),
            new Money(1000m),
            new Money(900m),
            _fixture.Create<DateTime>(),
            RequestStatus.Pending,
            null);

        // Act
        Common.Notifications.Notification notification = request.Approve(approveDate);

        // Assert
        request.Status.Should().Be(RequestStatus.Approved);
        request.FinishDate.Should().Be(approveDate);
        notification.Should().BeOfType<RequestFinishedSuccess>();
    }

    [Fact]
    public void Reject_ShouldSetStatusToRejected_AndSetFinishDate()
    {
        // Arrange
        DateTime rejectDate = _fixture.Create<DateTime>();
        ReceivableAdvanceRequest request = new(
            _fixture.Create<Guid>(),
            _fixture.Create<Guid>(),
            new Money(1000m),
            new Money(900m),
            _fixture.Create<DateTime>(),
            RequestStatus.Pending,
            null);

        // Act
        Common.Notifications.Notification notification = request.Reject(rejectDate);

        // Assert
        request.Status.Should().Be(RequestStatus.Rejected);
        request.FinishDate.Should().Be(rejectDate);
        notification.Should().BeOfType<RequestFinishedSuccess>();
    }

    [Fact]
    public void Approve_ShouldReturnAlreadyFinishedNotification_IfNotPending()
    {
        // Arrange
        ReceivableAdvanceRequest request = new(
            _fixture.Create<Guid>(),
            _fixture.Create<Guid>(),
            new Money(1000m),
            new Money(900m),
            _fixture.Create<DateTime>(),
            RequestStatus.Approved,
            _fixture.Create<DateTime>());

        // Act
        Common.Notifications.Notification notification = request.Approve(_fixture.Create<DateTime>());

        // Assert
        notification.Should().BeOfType<RequestAlreadyFinished>();
    }

    [Fact]
    public void Reject_ShouldReturnAlreadyFinishedNotification_IfNotPending()
    {
        // Arrange
        ReceivableAdvanceRequest request = new(
            _fixture.Create<Guid>(),
            _fixture.Create<Guid>(),
            new Money(1000m),
            new Money(900m),
            _fixture.Create<DateTime>(),
            RequestStatus.Approved,
            _fixture.Create<DateTime>());

        // Act
        Common.Notifications.Notification notification = request.Reject(_fixture.Create<DateTime>());

        // Assert
        notification.Should().BeOfType<RequestAlreadyFinished>();
    }
}