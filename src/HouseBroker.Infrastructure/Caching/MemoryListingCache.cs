using System.Collections.Concurrent;
using HouseBroker.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace HouseBroker.Infrastructure.Caching;

/// <summary>
/// In-memory cache implementation for listing reads (search and public detail).
/// </summary>
public sealed class MemoryListingCache : IListingCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly ConcurrentDictionary<string, byte> _keys = new();

    public MemoryListingCache(IMemoryCache memoryCache) => _memoryCache = memoryCache;

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        _memoryCache.TryGetValue(key, out T? value);
        return Task.FromResult(value);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow, CancellationToken cancellationToken = default) where T : class
    {
        _keys.TryAdd(key, 0);
        var options = new MemoryCacheEntryOptions();
        if (absoluteExpirationRelativeToNow.HasValue)
        {
            options.SetAbsoluteExpiration(absoluteExpirationRelativeToNow.Value);
        }

        options.RegisterPostEvictionCallback((k, _, _, _) =>
        {
            if (k is string s)
            {
                _keys.TryRemove(s, out _);
            }
        });

        _memoryCache.Set(key, value, options);
        return Task.CompletedTask;
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
        _keys.TryRemove(key, out _);
    }

    public void RemoveByPrefix(string prefix)
    {
        foreach (var key in _keys.Keys)
        {
            if (key.StartsWith(prefix, StringComparison.Ordinal))
            {
                Remove(key);
            }
        }
    }
}
