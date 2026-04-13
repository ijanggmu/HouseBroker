namespace HouseBroker.Application.Commissions;

public sealed record CommissionRateSnapshot(
    string SlabKey,
    decimal RatePercent,
    int Version,
    DateTimeOffset EffectiveFromUtc,
    DateTimeOffset? EffectiveToUtc);
