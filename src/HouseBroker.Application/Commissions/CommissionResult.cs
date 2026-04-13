namespace HouseBroker.Application.Commissions;

public readonly record struct CommissionResult(decimal RatePercent, decimal Amount, int RuleVersion, DateTimeOffset CalculatedOnUtc)
{
    public static CommissionResult Zero => new(0m, 0m, 0, DateTimeOffset.UtcNow);
}
