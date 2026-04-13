using Microsoft.AspNetCore.Identity;

namespace HouseBroker.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
