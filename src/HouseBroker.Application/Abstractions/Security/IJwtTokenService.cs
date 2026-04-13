namespace HouseBroker.Application.Abstractions.Security;

public interface IJwtTokenService
{
    string CreateAccessToken(string userId, string email, IReadOnlyCollection<string> roles);
}
