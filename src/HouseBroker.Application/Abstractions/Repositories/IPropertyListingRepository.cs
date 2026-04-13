using HouseBroker.Domain.Entities;
using HouseBroker.Domain.Enums;
using HouseBroker.Application.Listings;

namespace HouseBroker.Application.Abstractions.Repositories;

public interface IPropertyListingRepository
    : IRepository<PropertyListing, Guid>
{
    Task<PropertyListing?> GetByIdWithImagesAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<PropertyListing>> SearchAsync(
        string? city,
        string? location,
        decimal? minPrice,
        decimal? maxPrice,
        PropertyType? propertyType,
        bool onlyPublished,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
