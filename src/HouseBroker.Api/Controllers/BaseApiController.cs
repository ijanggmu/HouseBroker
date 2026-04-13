using System.Security.Claims;
using HouseBroker.Api.Contracts;
using HouseBroker.Api.Filters;
using HouseBroker.Application.Common.Results;
using HouseBroker.Application.Listings;
using Microsoft.AspNetCore.Mvc;

namespace HouseBroker.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected bool IsBroker => User.IsInRole(Domain.Common.ApplicationRoles.Broker);

    protected IActionResult OkResponse<T>(T data, string message = "Request completed successfully.")
        => Ok(ApiResponse<T>.Ok(data, message));

    protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data, string message = "Resource created successfully.")
        => CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, message));

    protected IActionResult NotFoundResponse(string message = "Resource not found.")
        => NotFound(ApiResponse<object>.Fail(message, traceId: HttpContext.TraceIdentifier));

    protected IActionResult UnauthorizedResponse(string message = "Unauthorized.")
        => Unauthorized(ApiResponse<object>.Fail(message, traceId: HttpContext.TraceIdentifier));

    protected IActionResult HandleServiceResult<T>(
        ServiceResult<T> result,
        Func<T, IActionResult>? onSuccess = null)
    {
        if (result.Succeeded && result.Value is not null)
        {
            return onSuccess is null
                ? OkResponse(result.Value, result.Message)
                : onSuccess(result.Value);
        }

        var payload = ApiResponse<object>.Fail(
            string.IsNullOrWhiteSpace(result.Message) ? "Request failed." : result.Message,
            result.Errors,
            HttpContext.TraceIdentifier);

        return result.ErrorType switch
        {
            ServiceErrorType.Validation => BadRequest(payload),
            ServiceErrorType.Unauthorized => Unauthorized(payload),
            ServiceErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, payload),
            ServiceErrorType.NotFound => NotFound(payload),
            ServiceErrorType.Conflict => Conflict(payload),
            _ => StatusCode(StatusCodes.Status500InternalServerError, payload)
        };
    }

    protected BrokerProfileSnapshot? CurrentBrokerProfile
        => HttpContext.Items.TryGetValue(BrokerProfileActionFilter.BrokerProfileItemKey, out var value)
            ? value as BrokerProfileSnapshot
            : null;
}
