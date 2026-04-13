using System.ComponentModel.DataAnnotations;

namespace HouseBroker.Application.Auth;

public sealed class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string DisplayName { get; init; } = string.Empty;

    [Phone]
    public string? Phone { get; init; }

    /// <summary>Must be either HouseSeeker or Broker.</summary>
    [Required]
    public string Role { get; init; } = string.Empty;
}
