using HouseBroker.Domain.Enums;

namespace HouseBroker.Application.Listings;

public sealed class PropertyImageDto
{
    public Guid Id { get; init; }

    public string Url { get; init; } = string.Empty;

    public int SortOrder { get; init; }
}

public class PublicListingDto
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public PropertyType PropertyType { get; init; }

    public string Location { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public string Features { get; init; } = string.Empty;

    public int? Bedrooms { get; init; }

    public int? Bathrooms { get; init; }

    public decimal? AreaSquareFeet { get; init; }

    public string BrokerDisplayName { get; init; } = string.Empty;

    public string BrokerEmail { get; init; } = string.Empty;

    public string? BrokerPhone { get; init; }

    public IReadOnlyList<PropertyImageDto> Images { get; init; } = Array.Empty<PropertyImageDto>();
}

public sealed class BrokerListingDto : PublicListingDto
{
    public decimal EstimatedCommissionRatePercent { get; init; }

    public decimal EstimatedCommissionAmount { get; init; }

    public int CommissionRuleVersion { get; init; }

    public DateTimeOffset CommissionCalculatedOnUtc { get; init; }
}

public class CreateListingRequest
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public PropertyType PropertyType { get; init; }

    public string Location { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public string Features { get; init; } = string.Empty;

    public int? Bedrooms { get; init; }

    public int? Bathrooms { get; init; }

    public decimal? AreaSquareFeet { get; init; }

    public bool IsPublished { get; init; } = true;

    public IReadOnlyList<string> ImageUrls { get; init; } = Array.Empty<string>();
}

public sealed class UpdateListingRequest : CreateListingRequest
{
}

public sealed class ListingSearchQuery
{
    public string? City { get; init; }

    public string? Location { get; init; }

    public decimal? MinPrice { get; init; }

    public decimal? MaxPrice { get; init; }

    public PropertyType? PropertyType { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 20;
}

public sealed class PagedResult<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    public required int Page { get; init; }

    public required int PageSize { get; init; }

    public required int TotalCount { get; init; }

    public int TotalPages => TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
