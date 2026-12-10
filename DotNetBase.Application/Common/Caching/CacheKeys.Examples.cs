using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Caching;

namespace DotNetBase.Application.Common.Caching
{
    public static partial class CacheKeys
    {
        public static class Examples
        {
            public static readonly CacheGroup Group = new("examples", CachePolicies.Default);

            public static readonly CacheKey<ExampleResponse[]> All = Group.Key<ExampleResponse[]>("all");

            public static CacheKey<ExampleResponse> ById(int id) => Group.Key<ExampleResponse>($"id:{id}");
        }
    }
}
