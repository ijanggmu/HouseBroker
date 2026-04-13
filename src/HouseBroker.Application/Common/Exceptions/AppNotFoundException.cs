namespace HouseBroker.Application.Common.Exceptions;

public sealed class AppNotFoundException : AppException
{
    public AppNotFoundException(string message) : base(message)
    {
    }

    public override int StatusCode => 404;
}
