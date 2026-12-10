namespace DotNetBase.Persistence.Caching
{
    /// <summary>
    /// Named set of cache keys sharing a key prefix, a default <see cref="CachePolicy"/> and an invalidation tag.
    /// All keys of a group can be removed at once with <c>ICacheService.RemoveGroupAsync</c>.
    /// </summary>
    public sealed class CacheGroup
    {
        public CacheGroup(string name, CachePolicy policy)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(policy);

            Name = name;
            Policy = policy;
            Tag = $"group:{name}";
        }

        public string Name { get; }

        public CachePolicy Policy { get; }

        internal string Tag { get; }

        /// <summary>Key <c>{group}:{name}</c> with the group's policy.</summary>
        public CacheKey<T> Key<T>(string name) => new(this, name, Policy);

        /// <summary>Key <c>{group}:{name}</c> with its own policy (still invalidated with the group).</summary>
        public CacheKey<T> Key<T>(string name, CachePolicy policy) => new(this, name, policy);

        public override string ToString() => Name;
    }
}
