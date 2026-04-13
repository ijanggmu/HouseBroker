namespace HouseBroker.Domain.Common;

/// <summary>
/// Base type for Domain entities to keep identity consistent across the model.
/// </summary>
/// <typeparam name="TKey">Primary key type.</typeparam>
public abstract class BaseEntity<TKey>
    where TKey : notnull
{
    public TKey Id { get; set; } = default!;
}

