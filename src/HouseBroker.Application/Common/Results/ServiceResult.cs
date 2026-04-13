namespace HouseBroker.Application.Common.Results;

public sealed class ServiceResult<T>
{
    public bool Succeeded { get; init; }

    public T? Value { get; init; }

    public string Message { get; init; } = string.Empty;

    public ServiceErrorType ErrorType { get; init; } = ServiceErrorType.Failure;

    public IReadOnlyDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>();

    public static ServiceResult<T> Success(T value, string message = "Request completed successfully.")
        => new()
        {
            Succeeded = true,
            Value = value,
            Message = message
        };

    public static ServiceResult<T> Fail(
        ServiceErrorType errorType,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
        => new()
        {
            Succeeded = false,
            ErrorType = errorType,
            Message = message,
            Errors = errors ?? new Dictionary<string, string[]>()
        };
}
