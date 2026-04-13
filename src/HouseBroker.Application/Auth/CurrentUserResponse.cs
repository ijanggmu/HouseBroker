namespace HouseBroker.Application.Auth;

public sealed class CurrentUserResponse
{
    public string? Id { get; init; }

    public string? Email { get; init; }

    public IReadOnlyList<string> Roles { get; init; } = [];
}
