using FluentAssertions;
using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Application.Commissions;
using HouseBroker.Domain.Common;
using Moq;

namespace HouseBroker.Tests;

public sealed class CommissionEngineTests
{
    [Theory]
    [InlineData(4_999_999.0, 2.0)]
    [InlineData(5_000_000.0, 1.75)]
    [InlineData(10_000_000.0, 1.75)]
    [InlineData(10_000_001.0, 1.5)]
    public async Task CalculateAsync_uses_database_rates_for_each_slab(double price, double expectedRate)
    {
        var now = DateTimeOffset.UtcNow;
        var repo = new Mock<ICommissionRateRuleRepository>();
        repo.Setup(x => x.GetActiveRatesBySlabKeyAsync(It.IsAny<DateTimeOffset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new Dictionary<string, CommissionRateSnapshot>
                {
                    [CommissionSlabKeys.BelowFiftyLakh] = new(CommissionSlabKeys.BelowFiftyLakh, 2.0m, 3, now, null),
                    [CommissionSlabKeys.BetweenFiftyLakhAndOneCrore] = new(CommissionSlabKeys.BetweenFiftyLakhAndOneCrore, 1.75m, 4, now, null),
                    [CommissionSlabKeys.AboveOneCrore] = new(CommissionSlabKeys.AboveOneCrore, 1.5m, 5, now, null)
                });

        var engine = new CommissionEngine(repo.Object);
        var priceDecimal = Convert.ToDecimal(price);
        var expectedDecimal = Convert.ToDecimal(expectedRate);
        var result = await engine.CalculateAsync(priceDecimal);

        result.RatePercent.Should().Be(expectedDecimal);
        result.Amount.Should().Be(Math.Round(priceDecimal * (expectedDecimal / 100m), 2, MidpointRounding.AwayFromZero));
        result.RuleVersion.Should().BeOneOf(3, 4, 5);
    }

    [Fact]
    public void ResolveRatePercent_matches_assignment_boundaries()
    {
        CommissionEngine.ResolveRatePercent(1m, 2m, 1.75m, 1.5m).Should().Be(2m);
        CommissionEngine.ResolveRatePercent(5_000_000m, 2m, 1.75m, 1.5m).Should().Be(1.75m);
        CommissionEngine.ResolveRatePercent(10_000_000.01m, 2m, 1.75m, 1.5m).Should().Be(1.5m);
    }

    [Fact]
    public async Task CalculateAsync_returns_zero_for_non_positive_price()
    {
        var repo = new Mock<ICommissionRateRuleRepository>();
        repo.Setup(x => x.GetActiveRatesBySlabKeyAsync(It.IsAny<DateTimeOffset>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, CommissionRateSnapshot>());

        var engine = new CommissionEngine(repo.Object);
        var result = await engine.CalculateAsync(0m);
        result.RatePercent.Should().Be(0m);
        result.Amount.Should().Be(0m);
        result.RuleVersion.Should().Be(0);
    }
}
