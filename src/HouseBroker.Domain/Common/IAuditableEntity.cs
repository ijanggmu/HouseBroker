namespace HouseBroker.Domain.Common;

public interface IAuditableEntity
{
    DateTimeOffset CreatedOnUtc { get; set; }

    string CreatedBy { get; set; }

    DateTimeOffset? LastUpdatedOnUtc { get; set; }

    string? LastUpdatedBy { get; set; }
}
