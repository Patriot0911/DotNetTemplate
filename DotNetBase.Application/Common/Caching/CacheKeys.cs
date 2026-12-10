namespace DotNetBase.Application.Common.Caching
{
    /// <summary>
    /// Catalog of all cache keys, one nested class per <see cref="DotNetBase.Persistence.Caching.CacheGroup"/>,
    /// one file per group (<c>CacheKeys.&lt;Group&gt;.cs</c>). Use: <c>cache.GetOrCreateAsync(CacheKeys.Examples.All, ...)</c>.
    /// </summary>
    public static partial class CacheKeys
    {
    }
}
