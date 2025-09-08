using AutoFixture;
using FluentAssertions;
using Moq;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Application.Queries.GetReceivableAdvanceRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReceivableAdvance.Tests.Application.Queries;

public class GetReceivableAdvanceRequestHandlerTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public async Task ExecuteAsync_ShouldReturnSuccessResult_WhenRequestExists()
    {
        // Arrange
        var requestId = Guid.NewGuid();
        var receivableAdvanceRequest = new ReceivableAdvanceRequest (
            id: requestId,
            creatorId: Guid.NewGuid(),
            requestValue: new (1000),
            netValue: new (950),
            requestDate: DateTime.UtcNow,
            status: RequestStatus.Approved,
            finishDate: DateTime.UtcNow.AddDays(1));
            

        var repositoryMock = new Mock<IReceivableAdvanceRequestRepository>();
        repositoryMock.Setup(x => x.GetByIdAsync(requestId))
            .ReturnsAsync(receivableAdvanceRequest);

        var handler = new GetReceivableAdvanceRequestHandler(repositoryMock.Object);
        var query = new GetReceivableAdvanceRequestQuery(requestId);

        // Act
        var result = await handler.ExecuteAsync(query);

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
        var requestId = Guid.NewGuid();
        var repositoryMock = new Mock<IReceivableAdvanceRequestRepository>();
        repositoryMock.Setup(x => x.GetByIdAsync(requestId))
            .ReturnsAsync((ReceivableAdvanceRequest?)null);

        var handler = new GetReceivableAdvanceRequestHandler(repositoryMock.Object);
        var query = new GetReceivableAdvanceRequestQuery(requestId);

        // Act
        var result = await handler.ExecuteAsync(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Notification.Should().BeOfType<ReceivableAdvanceRequestNotFound>();
    }
}
