using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Application.Listings;
using HouseBroker.Domain.Entities;
using HouseBroker.Domain.Enums;
using HouseBroker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HouseBroker.Infrastructure.Repositories;

public sealed class PropertyListingRepository : EfRepository<PropertyListing, Guid>, IPropertyListingRepository
{
    public PropertyListingRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<PropertyListing?> GetByIdWithImagesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Db.PropertyListings
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<PagedResult<PropertyListing>> SearchAsync(
        string? city,
        string? location,
        decimal? minPrice,
        decimal? maxPrice,
        PropertyType? propertyType,
        bool onlyPublished,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = Db.PropertyListings.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(x => x.City.Contains(city));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(x => x.Location.Contains(location) || x.City.Contains(location));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(x => x.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= maxPrice.Value);
        }

        if (propertyType.HasValue)
        {
            query = query.Where(x => x.PropertyType == propertyType.Value);
        }

        if (onlyPublished)
        {
            query = query.Where(x => x.IsPublished);
        }

        var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);

        var items = await query
            .OrderByDescending(x => x.CreatedOnUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Images)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new PagedResult<PropertyListing>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
