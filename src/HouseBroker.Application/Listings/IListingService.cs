using HouseBroker.Application.Common.Results;

namespace HouseBroker.Application.Listings;

public interface IListingService
{
    Task<ServiceResult<object>> GetForViewerAsync(Guid id, string? userId, bool isBroker, CancellationToken cancellationToken = default);

    Task<PublicListingDto?> GetPublicAsync(Guid id, CancellationToken cancellationToken = default);

    Task<BrokerListingDto?> GetForBrokerAsync(Guid id, string brokerUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult<PagedResult<PublicListingDto>>> SearchAsync(ListingSearchQuery query, CancellationToken cancellationToken = default);

    Task<ServiceResult<BrokerListingDto>> CreateAsync(CreateListingRequest request, string brokerUserId, BrokerProfileSnapshot broker, CancellationToken cancellationToken = default);

    Task<ServiceResult<BrokerListingDto>> UpdateAsync(Guid id, UpdateListingRequest request, string brokerUserId, BrokerProfileSnapshot broker, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteAsync(Guid id, string brokerUserId, CancellationToken cancellationToken = default);
}

public sealed record BrokerProfileSnapshot(string DisplayName, string Email, string? Phone);
