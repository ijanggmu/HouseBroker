namespace HouseBroker.Application.Abstractions.Caching;

/// <summary>
/// Thin cache abstraction so listing reads can be cached without tying the application layer to a specific cache implementation.
/// </summary>
public interface IListingCache
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow, CancellationToken cancellationToken = default) where T : class;

    void Remove(string key);

    void RemoveByPrefix(string prefix);
}
