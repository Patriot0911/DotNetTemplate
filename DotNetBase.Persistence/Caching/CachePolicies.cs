namespace DotNetBase.Persistence.Caching
{
    /// <summary>Predefined lifetimes. Pick one per <see cref="CacheGroup"/>; add a new one here rather than inline.</summary>
    public static class CachePolicies
    {
        /// <summary>Reference data / static dictionaries that change rarely (countries, statuses, settings).</summary>
        public static readonly CachePolicy Static = new(TimeSpan.FromHours(24), TimeSpan.FromMinutes(5));

        /// <summary>Regular entity reads that are invalidated on write.</summary>
        public static readonly CachePolicy Default = new(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(1));

        /// <summary>Volatile data where a short delay is acceptable (counters, aggregates, per-user views).</summary>
        public static readonly CachePolicy Short = new(TimeSpan.FromMinutes(1), TimeSpan.FromSeconds(15));
    }
}
