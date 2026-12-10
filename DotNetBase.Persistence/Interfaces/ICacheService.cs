using DotNetBase.Persistence.Caching;

namespace DotNetBase.Persistence.Interfaces
{
    /// <summary>
    /// Two-level cache (in-process L1 + Redis L2). Keys are typed <see cref="CacheKey{T}"/> instances,
    /// declared in <c>DotNetBase.Application/Common/Caching/CacheKeys.*.cs</c>.
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Returns the cached value or runs <paramref name="factory"/> and caches its result.
        /// Concurrent misses for the same key on one instance run the factory once.
        /// Exceptions from the factory propagate and are not cached.
        /// </summary>
        ValueTask<T> GetOrCreateAsync<T>(CacheKey<T> key, Func<CancellationToken, ValueTask<T>> factory, CancellationToken cancellationToken);

        /// <summary>Writes a value, overwriting any existing entry.</summary>
        ValueTask SetAsync<T>(CacheKey<T> key, T value, CancellationToken cancellationToken);

        /// <summary>Removes one entry.</summary>
        ValueTask RemoveAsync<T>(CacheKey<T> key, CancellationToken cancellationToken);

        /// <summary>Invalidates every entry of the group.</summary>
        ValueTask RemoveGroupAsync(CacheGroup group, CancellationToken cancellationToken);

        /// <summary>Invalidates every entry of this application.</summary>
        ValueTask ClearAsync(CancellationToken cancellationToken);
    }
}
