using HouseBroker.Domain.Common;
using HouseBroker.Domain.Enums;

namespace HouseBroker.Domain.Entities;

/// <summary>
/// Core aggregate for a broker-owned property listing. Commission fields are persisted but must not be exposed to non-owners.
/// </summary>
public class PropertyListing : AuditableEntity<Guid>
{
    public string BrokerId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public PropertyType PropertyType { get; set; }

    /// <summary>Free-form location label (e.g. neighbourhood).</summary>
    public string Location { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public decimal Price { get; set; }

    /// <summary>Comma-separated or short text feature list for search and display.</summary>
    public string Features { get; set; } = string.Empty;

    public int? Bedrooms { get; set; }

    public int? Bathrooms { get; set; }

    public decimal? AreaSquareFeet { get; set; }

    public decimal EstimatedCommissionRatePercent { get; set; }

    public decimal EstimatedCommissionAmount { get; set; }

    public int CommissionRuleVersion { get; set; }

    public DateTimeOffset CommissionCalculatedOnUtc { get; set; }

    public string BrokerDisplayName { get; set; } = string.Empty;

    public string BrokerEmail { get; set; } = string.Empty;

    public string? BrokerPhone { get; set; }

    public bool IsPublished { get; set; } = true;

    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
}
