using HouseBroker.Application.Abstractions.Caching;
using HouseBroker.Application.Commissions;
using HouseBroker.Application.Common.Results;
using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Domain.Entities;

namespace HouseBroker.Application.Listings;

/// <summary>
/// Orchestrates listing CRUD, search, caching, and commission persistence for broker-owned listings.
/// </summary>
public sealed class ListingService : IListingService
{
    private const string SearchCachePrefix = "listing-search:";

    private readonly IPropertyListingRepository _repository;
    private readonly ICommissionEngine _commissionEngine;
    private readonly IListingCache _cache;

    public ListingService(
        IPropertyListingRepository repository,
        ICommissionEngine commissionEngine,
        IListingCache cache)
    {
        _repository = repository;
        _commissionEngine = commissionEngine;
        _cache = cache;
    }

    public async Task<ServiceResult<object>> GetForViewerAsync(Guid id, string? userId, bool isBroker, CancellationToken cancellationToken = default)
    {
        if (isBroker && !string.IsNullOrWhiteSpace(userId))
        {
            var brokerView = await GetForBrokerAsync(id, userId, cancellationToken).ConfigureAwait(false);
            if (brokerView is not null)
            {
                return ServiceResult<object>.Success(brokerView);
            }
        }

        var pub = await GetPublicAsync(id, cancellationToken).ConfigureAwait(false);
        return pub is null
            ? ServiceResult<object>.Fail(ServiceErrorType.NotFound, "Listing not found.")
            : ServiceResult<object>.Success(pub);
    }

    public async Task<PublicListingDto?> GetPublicAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"listing-public:{id}";
        var cached = await _cache.GetAsync<PublicListingDto>(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
        {
            return cached;
        }

        var entity = await _repository.GetByIdWithImagesAsync(id, cancellationToken).ConfigureAwait(false);
        if (entity is null || !entity.IsPublished)
        {
            return null;
        }

        var dto = MapPublic(entity);
        await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(2), cancellationToken).ConfigureAwait(false);
        return dto;
    }

    public async Task<BrokerListingDto?> GetForBrokerAsync(Guid id, string brokerUserId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdWithImagesAsync(id, cancellationToken).ConfigureAwait(false);
        if (entity is null || entity.BrokerId != brokerUserId)
        {
            return null;
        }

        return MapBroker(entity);
    }

    public async Task<ServiceResult<PagedResult<PublicListingDto>>> SearchAsync(ListingSearchQuery query, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"{SearchCachePrefix}{query.City}|{query.Location}|{query.MinPrice}|{query.MaxPrice}|{query.PropertyType}|{query.Page}|{query.PageSize}";
        var cached = await _cache.GetAsync<PagedResult<PublicListingDto>>(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
        {
            return ServiceResult<PagedResult<PublicListingDto>>.Success(cached);
        }

        var page = await _repository.SearchAsync(
                query.City,
                query.Location,
                query.MinPrice,
                query.MaxPrice,
                query.PropertyType,
                onlyPublished: true,
                query.Page,
                query.PageSize,
                cancellationToken)
            .ConfigureAwait(false);

        var result = new PagedResult<PublicListingDto>
        {
            Items = page.Items.Select(MapPublic).ToList(),
            Page = page.Page,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount
        };

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false);
        return ServiceResult<PagedResult<PublicListingDto>>.Success(result);
    }

    public async Task<ServiceResult<BrokerListingDto>> CreateAsync(
        CreateListingRequest request,
        string brokerUserId,
        BrokerProfileSnapshot broker,
        CancellationToken cancellationToken = default)
    {
        var commission = await _commissionEngine.CalculateAsync(request.Price, cancellationToken).ConfigureAwait(false);

        var listingId = Guid.NewGuid();
        var listing = new PropertyListing
        {
            Id = listingId,
            BrokerId = brokerUserId,
            Title = request.Title,
            Description = request.Description,
            PropertyType = request.PropertyType,
            Location = request.Location,
            City = request.City,
            Country = request.Country,
            Price = request.Price,
            Features = request.Features,
            Bedrooms = request.Bedrooms,
            Bathrooms = request.Bathrooms,
            AreaSquareFeet = request.AreaSquareFeet,
            EstimatedCommissionRatePercent = commission.RatePercent,
            EstimatedCommissionAmount = commission.Amount,
            CommissionRuleVersion = commission.RuleVersion,
            CommissionCalculatedOnUtc = commission.CalculatedOnUtc,
            BrokerDisplayName = broker.DisplayName,
            BrokerEmail = broker.Email,
            BrokerPhone = broker.Phone,
            IsPublished = request.IsPublished,
            Images = request.ImageUrls.Select((url, index) => new PropertyImage
            {
                Id = Guid.NewGuid(),
                PropertyListingId = listingId,
                Url = url,
                SortOrder = index
            }).ToList()
        };

        await _repository.AddAsync(listing, cancellationToken).ConfigureAwait(false);
        InvalidateSearchCache();
        return ServiceResult<BrokerListingDto>.Success(MapBroker(listing), "Listing created successfully.");
    }

    public async Task<ServiceResult<BrokerListingDto>> UpdateAsync(
        Guid id,
        UpdateListingRequest request,
        string brokerUserId,
        BrokerProfileSnapshot broker,
        CancellationToken cancellationToken = default)
    {
        var listing = await _repository.GetByIdWithImagesAsync(id, cancellationToken).ConfigureAwait(false);
        if (listing is null || listing.BrokerId != brokerUserId)
        {
            return ServiceResult<BrokerListingDto>.Fail(ServiceErrorType.NotFound, "Listing not found.");
        }

        var commission = await _commissionEngine.CalculateAsync(request.Price, cancellationToken).ConfigureAwait(false);

        listing.Title = request.Title;
        listing.Description = request.Description;
        listing.PropertyType = request.PropertyType;
        listing.Location = request.Location;
        listing.City = request.City;
        listing.Country = request.Country;
        listing.Price = request.Price;
        listing.Features = request.Features;
        listing.Bedrooms = request.Bedrooms;
        listing.Bathrooms = request.Bathrooms;
        listing.AreaSquareFeet = request.AreaSquareFeet;
        listing.IsPublished = request.IsPublished;
        listing.EstimatedCommissionRatePercent = commission.RatePercent;
        listing.EstimatedCommissionAmount = commission.Amount;
        listing.CommissionRuleVersion = commission.RuleVersion;
        listing.CommissionCalculatedOnUtc = commission.CalculatedOnUtc;
        listing.BrokerDisplayName = broker.DisplayName;
        listing.BrokerEmail = broker.Email;
        listing.BrokerPhone = broker.Phone;

        listing.Images.Clear();
        var order = 0;
        foreach (var url in request.ImageUrls)
        {
            listing.Images.Add(new PropertyImage
            {
                Id = Guid.NewGuid(),
                PropertyListingId = listing.Id,
                Url = url,
                SortOrder = order++
            });
        }

        await _repository.UpdateAsync(listing, cancellationToken).ConfigureAwait(false);
        InvalidateSearchCache();
        _cache.Remove($"listing-public:{id}");
        return ServiceResult<BrokerListingDto>.Success(MapBroker(listing), "Listing updated successfully.");
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id, string brokerUserId, CancellationToken cancellationToken = default)
    {
        var listing = await _repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (listing is null || listing.BrokerId != brokerUserId)
        {
            return ServiceResult<bool>.Fail(ServiceErrorType.NotFound, "Listing not found.");
        }

        await _repository.DeleteAsync(listing, cancellationToken).ConfigureAwait(false);
        InvalidateSearchCache();
        _cache.Remove($"listing-public:{id}");
        return ServiceResult<bool>.Success(true, "Listing deleted successfully.");
    }

    private void InvalidateSearchCache() => _cache.RemoveByPrefix(SearchCachePrefix);

    private static PublicListingDto MapPublic(PropertyListing entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Description = entity.Description,
        PropertyType = entity.PropertyType,
        Location = entity.Location,
        City = entity.City,
        Country = entity.Country,
        Price = entity.Price,
        Features = entity.Features,
        Bedrooms = entity.Bedrooms,
        Bathrooms = entity.Bathrooms,
        AreaSquareFeet = entity.AreaSquareFeet,
        BrokerDisplayName = entity.BrokerDisplayName,
        BrokerEmail = entity.BrokerEmail,
        BrokerPhone = entity.BrokerPhone,
        Images = entity.Images.OrderBy(i => i.SortOrder).Select(i => new PropertyImageDto
        {
            Id = i.Id,
            Url = i.Url,
            SortOrder = i.SortOrder
        }).ToList()
    };

    private static BrokerListingDto MapBroker(PropertyListing entity)
    {
        var pub = MapPublic(entity);
        return new BrokerListingDto
        {
            Id = pub.Id,
            Title = pub.Title,
            Description = pub.Description,
            PropertyType = pub.PropertyType,
            Location = pub.Location,
            City = pub.City,
            Country = pub.Country,
            Price = pub.Price,
            Features = pub.Features,
            Bedrooms = pub.Bedrooms,
            Bathrooms = pub.Bathrooms,
            AreaSquareFeet = pub.AreaSquareFeet,
            BrokerDisplayName = pub.BrokerDisplayName,
            BrokerEmail = pub.BrokerEmail,
            BrokerPhone = pub.BrokerPhone,
            Images = pub.Images,
            EstimatedCommissionRatePercent = entity.EstimatedCommissionRatePercent,
            EstimatedCommissionAmount = entity.EstimatedCommissionAmount,
            CommissionRuleVersion = entity.CommissionRuleVersion,
            CommissionCalculatedOnUtc = entity.CommissionCalculatedOnUtc
        };
    }
}
