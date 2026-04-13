using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HouseBroker.Application.Abstractions.Security;
using HouseBroker.Application.Auth;
using HouseBroker.Application.Common.Results;
using HouseBroker.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

        var create = await _users.CreateAsync(user, request.Password);
        if (!create.Succeeded)
        {
            var errors = create.Errors
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Code) ? string.Empty : x.Code)
                .ToDictionary(x => x.Key, x => x.Select(e => e.Description).ToArray());

            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Validation, "Registration failed.", errors);
        }

        await _users.AddToRoleAsync(user, request.Role);
        var auth = await BuildAuthResponseAsync(user, request.Email);
        return ServiceResult<AuthResponse>.Success(auth, "User registered successfully.");
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return InvalidCredentials();
        }

        var valid = await _users.CheckPasswordAsync(user, request.Password);
        if (!valid)
        {
            return InvalidCredentials();
        }

        var auth = await BuildAuthResponseAsync(user, request.Email);
        return ServiceResult<AuthResponse>.Success(auth, "Login successful.");
    }

    public async Task<ServiceResult<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Validation, "Refresh token is required.");
        }

        var hash = HashRefreshToken(request.RefreshToken);
        var user = await _users.Users.FirstOrDefaultAsync(x => x.RefreshTokenHash == hash, cancellationToken);
        if (user is null || user.RefreshTokenExpiresUtc is null || user.RefreshTokenExpiresUtc <= DateTimeOffset.UtcNow || user.RefreshTokenRevokedUtc is not null)
        {
            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Unauthorized, "Invalid or expired refresh token.");
        }

        var auth = await BuildAuthResponseAsync(user, user.Email ?? string.Empty);
        return ServiceResult<AuthResponse>.Success(auth, "Token refreshed successfully.");
    }

    public async Task<ServiceResult<bool>> RevokeRefreshTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null)
        {
            return ServiceResult<bool>.Fail(ServiceErrorType.NotFound, "User not found.");
        }

        user.RefreshTokenHash = null;
        user.RefreshTokenRevokedUtc = DateTimeOffset.UtcNow;
        user.RefreshTokenExpiresUtc = null;
        user.RefreshTokenCreatedUtc = null;

        var update = await _users.UpdateAsync(user);
        if (!update.Succeeded)
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.Failure,
                "Failed to revoke refresh token.",
                update.Errors.GroupBy(e => e.Code).ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));
        }

        return ServiceResult<bool>.Success(true, "Refresh token revoked successfully.");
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
        var refreshToken = CreateRefreshToken();
        var refreshTokenExpiresAtUtc = DateTimeOffset.UtcNow.AddDays(_jwt.RefreshTokenExpiryDays);

        user.RefreshTokenHash = HashRefreshToken(refreshToken);
        user.RefreshTokenCreatedUtc = DateTimeOffset.UtcNow;
        user.RefreshTokenExpiresUtc = refreshTokenExpiresAtUtc;
        user.RefreshTokenRevokedUtc = null;

        var update = await _users.UpdateAsync(user);
        if (!update.Succeeded)
        {
            throw new InvalidOperationException("Unable to persist refresh token for user.");
        }

        var roles = (await _users.GetRolesAsync(user)).ToArray();
        var token = _tokens.CreateAccessToken(user.Id, user.Email ?? fallbackEmail, roles);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email ?? fallbackEmail,
            Roles = roles.ToList(),
            AccessToken = token,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc
        };
    }

    private static string CreateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    private static string HashRefreshToken(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static ServiceResult<AuthResponse> InvalidCredentials()
        => ServiceResult<AuthResponse>.Fail(
            ServiceErrorType.Unauthorized,
            "Invalid email or password.",
            new Dictionary<string, string[]>
        {
            [string.Empty] = ["Invalid email or password."]
        });
}
