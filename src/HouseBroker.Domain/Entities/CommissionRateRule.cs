using HouseBroker.Domain.Common;

namespace HouseBroker.Domain.Entities;

/// <summary>
/// Configurable commission percentage per assignment slab. Price band logic lives in the application commission engine.
/// </summary>
public class CommissionRateRule : AuditableEntity<int>
{
    public string SlabKey { get; set; } = string.Empty;

    public decimal RatePercent { get; set; }

    public int Version { get; set; }

    public DateTimeOffset EffectiveFromUtc { get; set; }

    public DateTimeOffset? EffectiveToUtc { get; set; }

    public bool IsActive { get; set; } = true;
}
