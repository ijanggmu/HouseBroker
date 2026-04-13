namespace HouseBroker.Domain.Common;

/// <summary>
/// Stable keys for commission rate rows in MSSQL. Boundaries are enforced in <see cref="HouseBroker.Application.Commissions.CommissionEngine"/>.
/// </summary>
public static class CommissionSlabKeys
{
    public const string BelowFiftyLakh = nameof(BelowFiftyLakh);
    public const string BetweenFiftyLakhAndOneCrore = nameof(BetweenFiftyLakhAndOneCrore);
    public const string AboveOneCrore = nameof(AboveOneCrore);
}
