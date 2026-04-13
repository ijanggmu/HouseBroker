using System.Diagnostics;
using HouseBroker.Api.Contracts;
using HouseBroker.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HouseBroker.Api.Exceptions;

/// <summary>
/// Maps unhandled exceptions to a standard API error envelope with stable trace correlation.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IHostEnvironment _environment;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IHostEnvironment environment, ILogger<GlobalExceptionHandler> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        var (statusCode, message, errors) = MapException(exception);
        var safeMessage = !_environment.IsDevelopment() && statusCode == StatusCodes.Status500InternalServerError
            ? "An unexpected error occurred. Reference the traceId when contacting support."
            : message;

        var response = ApiResponse<object>.Fail(safeMessage, errors, traceId);
        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken: cancellationToken).ConfigureAwait(false);
        return true;
    }

    private static (int StatusCode, string Message, IReadOnlyDictionary<string, string[]>? Errors) MapException(Exception exception) => exception switch
    {
        AppException appEx => (appEx.StatusCode, appEx.Message, appEx.Errors),
        FluentValidation.ValidationException validationEx => (
            StatusCodes.Status400BadRequest,
            "Validation failed.",
            validationEx.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray())),
        ArgumentNullException or ArgumentException => (StatusCodes.Status400BadRequest, exception.Message, null),
        KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message, null),
        UnauthorizedAccessException => (StatusCodes.Status403Forbidden, exception.Message, null),
        InvalidOperationException => (StatusCodes.Status400BadRequest, exception.Message, null),
        _ => (StatusCodes.Status500InternalServerError, exception.Message, null)
    };
}
