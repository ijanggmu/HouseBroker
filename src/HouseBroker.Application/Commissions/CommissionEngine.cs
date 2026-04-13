using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Domain.Common;

namespace HouseBroker.Application.Commissions;

/// <summary>
/// Application-layer commission engine. Slab boundaries follow the assignment; percentages are loaded from MSSQL.
/// </summary>
public sealed class CommissionEngine : ICommissionEngine
{
    public const decimal FiftyLakh = 5_000_000m;
    public const decimal OneCrore = 10_000_000m;

    private readonly ICommissionRateRuleRepository _rules;

    public CommissionEngine(ICommissionRateRuleRepository rules) => _rules = rules;

    public async Task<CommissionResult> CalculateAsync(decimal price, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        if (price <= 0m)
        {
            return new CommissionResult(0m, 0m, 0, now);
        }

        var rates = await _rules.GetActiveRatesBySlabKeyAsync(now, cancellationToken).ConfigureAwait(false);

        var below = rates.GetValueOrDefault(CommissionSlabKeys.BelowFiftyLakh, new CommissionRateSnapshot(CommissionSlabKeys.BelowFiftyLakh, 2.0m, 1, now, null));
        var mid = rates.GetValueOrDefault(CommissionSlabKeys.BetweenFiftyLakhAndOneCrore, new CommissionRateSnapshot(CommissionSlabKeys.BetweenFiftyLakhAndOneCrore, 1.75m, 1, now, null));
        var above = rates.GetValueOrDefault(CommissionSlabKeys.AboveOneCrore, new CommissionRateSnapshot(CommissionSlabKeys.AboveOneCrore, 1.5m, 1, now, null));

        var selected = ResolveRate(price, below, mid, above);
        var ratePercent = selected.RatePercent;
        var amount = Math.Round(price * (ratePercent / 100m), 2, MidpointRounding.AwayFromZero);
        return new CommissionResult(ratePercent, amount, selected.Version, now);
    }

    public static CommissionRateSnapshot ResolveRate(
        decimal price,
        CommissionRateSnapshot belowRate,
        CommissionRateSnapshot midRate,
        CommissionRateSnapshot aboveRate)
    {
        if (price < FiftyLakh)
        {
            return belowRate;
        }

        if (price <= OneCrore)
        {
            return midRate;
        }

        return aboveRate;
    }

    public static decimal ResolveRatePercent(decimal price, decimal belowRate, decimal midRate, decimal aboveRate)
    {
        if (price < FiftyLakh)
        {
            return belowRate;
        }

        if (price <= OneCrore)
        {
            return midRate;
        }

        return aboveRate;
    }
}
