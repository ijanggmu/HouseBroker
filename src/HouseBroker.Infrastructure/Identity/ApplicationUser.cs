using Microsoft.AspNetCore.Identity;

namespace HouseBroker.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    public string? RefreshTokenHash { get; set; }

    public DateTimeOffset? RefreshTokenCreatedUtc { get; set; }

    public DateTimeOffset? RefreshTokenExpiresUtc { get; set; }

    public DateTimeOffset? RefreshTokenRevokedUtc { get; set; }
}
