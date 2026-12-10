using DotNetBase.Persistence.Caching;
using DotNetBase.Persistence.Interfaces;
using Microsoft.Extensions.Caching.Hybrid;

namespace DotNetBase.Persistence.Services
{
    public class CacheService(HybridCache cache) : ICacheService
    {
        // HybridCache wildcard tag: matches every entry.
        private const string AllTag = "*";

        public ValueTask<T> GetOrCreateAsync<T>(CacheKey<T> key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken cancellationToken) =>
            cache.GetOrCreateAsync(key.Value, factory, key.Policy.EntryOptions, key.Tags, cancellationToken);

        public ValueTask SetAsync<T>(CacheKey<T> key, T value, CancellationToken cancellationToken) =>
            cache.SetAsync(key.Value, value, key.Policy.EntryOptions, key.Tags, cancellationToken);

        public ValueTask RemoveAsync<T>(CacheKey<T> key, CancellationToken cancellationToken) =>
            cache.RemoveAsync(key.Value, cancellationToken);

        public ValueTask RemoveGroupAsync(CacheGroup group, CancellationToken cancellationToken) =>
            cache.RemoveByTagAsync(group.Tag, cancellationToken);

        public ValueTask ClearAsync(CancellationToken cancellationToken) =>
            cache.RemoveByTagAsync(AllTag, cancellationToken);
    }
}
