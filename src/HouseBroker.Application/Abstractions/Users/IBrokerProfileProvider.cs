using HouseBroker.Application.Listings;

namespace HouseBroker.Application.Abstractions.Users;

public interface IBrokerProfileProvider
{
    Task<BrokerProfileSnapshot?> GetAsync(string userId, CancellationToken cancellationToken = default);
}
