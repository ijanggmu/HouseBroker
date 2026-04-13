using System.Security.Claims;
using HouseBroker.Application.Abstractions.Security;
using HouseBroker.Application.Auth;
using HouseBroker.Application.Common.Results;
using HouseBroker.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HouseBroker.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IJwtTokenService _tokens;
    private readonly JwtOptions _jwt;

    public AuthService(
        UserManager<ApplicationUser> users,
        IJwtTokenService tokens,
        IOptions<JwtOptions> jwtOptions)
    {
        _users = users;
        _tokens = tokens;
        _jwt = jwtOptions.Value;
    }

    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName,
            PhoneNumber = request.Phone
        };

        var create = await _users.CreateAsync(user, request.Password).ConfigureAwait(false);
        if (!create.Succeeded)
        {
            var errors = create.Errors
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Code) ? string.Empty : x.Code)
                .ToDictionary(x => x.Key, x => x.Select(e => e.Description).ToArray());

            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Validation, "Registration failed.", errors);
        }

        await _users.AddToRoleAsync(user, request.Role).ConfigureAwait(false);
        var auth = await BuildAuthResponseAsync(user, request.Email).ConfigureAwait(false);
        return ServiceResult<AuthResponse>.Success(auth, "User registered successfully.");
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email).ConfigureAwait(false);
        if (user is null)
        {
            return InvalidCredentials();
        }

        var valid = await _users.CheckPasswordAsync(user, request.Password).ConfigureAwait(false);
        if (!valid)
        {
            return InvalidCredentials();
        }

        var auth = await BuildAuthResponseAsync(user, request.Email).ConfigureAwait(false);
        return ServiceResult<AuthResponse>.Success(auth, "Login successful.");
    }

    public CurrentUserResponse GetCurrentUser(ClaimsPrincipal user)
        => new()
        {
            Id = user.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = user.FindFirstValue(ClaimTypes.Email),
            Roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        };

    private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user, string fallbackEmail)
    {
        var roles = (await _users.GetRolesAsync(user).ConfigureAwait(false)).ToArray();
        var token = _tokens.CreateAccessToken(user.Id, user.Email ?? fallbackEmail, roles);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email ?? fallbackEmail,
            Roles = roles.ToList(),
            AccessToken = token,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(_jwt.ExpiryMinutes)
        };
    }

    private static ServiceResult<AuthResponse> InvalidCredentials()
        => ServiceResult<AuthResponse>.Fail(
            ServiceErrorType.Unauthorized,
            "Invalid email or password.",
            new Dictionary<string, string[]>
        {
            [string.Empty] = ["Invalid email or password."]
        });
}
