namespace HouseBroker.Application.Common.Exceptions;

public sealed class AppValidationException : AppException
{
    private readonly IReadOnlyDictionary<string, string[]> _errors;

    public AppValidationException(string message, IReadOnlyDictionary<string, string[]> errors)
        : base(message)
    {
        _errors = errors;
    }

    public override int StatusCode => 400;

    public override IReadOnlyDictionary<string, string[]> Errors => _errors;
}
