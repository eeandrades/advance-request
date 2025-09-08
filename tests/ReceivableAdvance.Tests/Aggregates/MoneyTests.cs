using AutoFixture;
using FluentAssertions;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;

namespace ReceivableAdvance.Tests.Aggregates;

public class MoneyTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void Constructor_ShouldRoundAmountToTwoDecimalPlaces()
    {
        // Arrange
        decimal value = 123.4567m;

        // Act
        Money money = new(value);

        // Assert
        money.Amount.Should().Be(123.46m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Constructor_ShouldThrowIfNegativeOrZero(decimal value)
    {
        // Act
        Action act = () => new Money(value);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SubtractionOperator_ShouldSubtractAmounts()
    {
        // Arrange
        Money a = new(100m);
        Money b = new(40m);

        // Act
        Money result = a - b;

        // Assert
        result.Amount.Should().Be(60m);
    }

    [Fact]
    public void MultiplicationOperator_ShouldMultiplyAmountByFactor()
    {
        // Arrange
        Money a = new(50m);
        decimal factor = 2.5m;

        // Act
        Money result = a * factor;

        // Assert
        result.Amount.Should().Be(125m);
    }

    [Fact]
    public void ImplicitConversionFromDecimal_ShouldCreateMoney()
    {
        // Arrange
        decimal value = 77.77m;

        // Act
        Money money = value;

        // Assert
        money.Amount.Should().Be(77.77m);
    }

    [Fact]
    public void ImplicitConversionToDecimal_ShouldReturnAmount()
    {
        // Arrange
        Money money = new(88.88m);

        // Act
        decimal value = money;

        // Assert
        value.Should().Be(88.88m);
    }
}