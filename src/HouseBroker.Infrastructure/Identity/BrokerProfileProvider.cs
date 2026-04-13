using HouseBroker.Application.Abstractions.Users;
using HouseBroker.Application.Listings;
using Microsoft.AspNetCore.Identity;

namespace HouseBroker.Infrastructure.Identity;

public sealed class BrokerProfileProvider : IBrokerProfileProvider
{
    private readonly UserManager<ApplicationUser> _users;

    public BrokerProfileProvider(UserManager<ApplicationUser> users) => _users = users;

    public async Task<BrokerProfileSnapshot?> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _users.FindByIdAsync(userId).ConfigureAwait(false);
        return user is null ? null : new BrokerProfileSnapshot(user.DisplayName, user.Email ?? string.Empty, user.PhoneNumber);
    }
}
