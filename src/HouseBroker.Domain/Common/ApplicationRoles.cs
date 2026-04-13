namespace HouseBroker.Domain.Common;

/// <summary>
/// ASP.NET Identity role names used to distinguish house seekers from brokers at authentication time.
/// </summary>
public static class ApplicationRoles
{
    public const string HouseSeeker = nameof(HouseSeeker);
    public const string Broker = nameof(Broker);
}
