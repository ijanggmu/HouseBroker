namespace HouseBroker.Domain.Common;

/// <summary>
/// Base type for entities that require create/update audit metadata.
/// </summary>
/// <typeparam name="TKey">Primary key type.</typeparam>
public abstract class AuditableEntity<TKey> : BaseEntity<TKey>, IAuditableEntity
    where TKey : notnull
{
    public DateTimeOffset CreatedOnUtc { get; set; }

    public string CreatedBy { get; set; } = "system";

    public DateTimeOffset? LastUpdatedOnUtc { get; set; }

    public string? LastUpdatedBy { get; set; }
}
