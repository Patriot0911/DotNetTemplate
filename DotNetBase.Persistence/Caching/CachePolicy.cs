using Microsoft.Extensions.Caching.Hybrid;

namespace DotNetBase.Persistence.Caching
{
    /// <summary>Lifetime of a cache entry. Predefined values: <see cref="CachePolicies"/>.</summary>
    public sealed class CachePolicy
    {
        public CachePolicy(TimeSpan expiration, TimeSpan localExpiration)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiration, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(localExpiration, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(localExpiration, expiration);

            Expiration = expiration;
            LocalExpiration = localExpiration;
            EntryOptions = new HybridCacheEntryOptions
            {
                Expiration = expiration,
                LocalCacheExpiration = localExpiration
            };
        }

        /// <summary>Lifetime in Redis (shared by all API instances).</summary>
        public TimeSpan Expiration { get; }

        /// <summary>
        /// Lifetime of the in-process copy. Invalidation is not pushed to other instances, so this is the longest
        /// time another instance may serve a stale value after a remove.
        /// </summary>
        public TimeSpan LocalExpiration { get; }

        internal HybridCacheEntryOptions EntryOptions { get; }
    }
}
