namespace HouseBroker.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message) : base(message)
    {
    }

    public abstract int StatusCode { get; }

    public virtual string ErrorCode => GetType().Name;

    public virtual IReadOnlyDictionary<string, string[]> Errors
        => new Dictionary<string, string[]>
        {
            [string.Empty] = [Message]
        };
}
