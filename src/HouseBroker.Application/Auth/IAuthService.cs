using System.Security.Claims;
using HouseBroker.Application.Common.Results;

namespace HouseBroker.Application.Auth;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    CurrentUserResponse GetCurrentUser(ClaimsPrincipal user);
}
