namespace HouseBroker.Application.Auth;

public sealed class AuthResponse
{
    public required string UserId { get; init; }

    public required string Email { get; init; }

    public required IReadOnlyList<string> Roles { get; init; }

    public required string AccessToken { get; init; }

    public DateTimeOffset ExpiresAtUtc { get; init; }

    public required string RefreshToken { get; init; }

    public DateTimeOffset RefreshTokenExpiresAtUtc { get; init; }
}
