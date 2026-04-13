namespace HouseBroker.Application.Abstractions.Security;

public interface ICurrentUserContext
{
    string UserIdOrSystem { get; }
}
