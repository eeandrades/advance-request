using FluentAssertions;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Aggregates;

public class StandardReceivableAdvanceFeePolicyTests
{
    [Fact]
    public async Task GetFeeFor_ShouldReturnStandardFee()
    {
        // Arrange
        StandardReceivableAdvanceFeePolicy policy = new();
        ReceivableAdvanceFeePolicyArgs args = new(
            CreatorId: Guid.NewGuid(),
            RequestValue: new Money(1000m),
            RequestDate: DateTime.UtcNow);

        // Act
        Percentage fee = await policy.GetFeeFor(args);

        // Assert
        fee.Value.Should().Be(0.05m); // 5% as fraction
    }
}