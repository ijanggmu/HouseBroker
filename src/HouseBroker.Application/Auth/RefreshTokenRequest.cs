using System.ComponentModel.DataAnnotations;

namespace HouseBroker.Application.Auth;

public sealed class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; init; } = string.Empty;
}
