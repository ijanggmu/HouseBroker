using HouseBroker.Domain.Common;

namespace HouseBroker.Domain.Entities;

public class PropertyImage : AuditableEntity<Guid>
{
    public Guid PropertyListingId { get; set; }

    public PropertyListing PropertyListing { get; set; } = null!;

    /// <summary>URL or storage path for the image, suitable for third-party clients.</summary>
    public string Url { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
