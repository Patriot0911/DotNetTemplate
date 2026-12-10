namespace DotNetBase.Persistence.Caching
{
    /// <summary>
    /// Typed cache key: binds the stored value type <typeparamref name="T"/> to a key string and its lifetime,
    /// so a key cannot be read as the wrong type. Create via <see cref="CacheGroup.Key{T}(string)"/>.
    /// </summary>
    public sealed class CacheKey<T>
    {
        internal CacheKey(CacheGroup group, string name, CachePolicy policy)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(policy);

            Group = group;
            Policy = policy;
            Value = $"{group.Name}:{name}";
            Tags = [group.Tag];
        }

        public CacheGroup Group { get; }

        public CachePolicy Policy { get; }

        /// <summary>Full key, without the instance prefix (<c>Caching:KeyPrefix</c>).</summary>
        public string Value { get; }

        internal string[] Tags { get; }

        public override string ToString() => Value;
    }
}
