using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace DotNetBase.WebAPI.Configurations
{
    public static class RateLimitPolicies
    {
        public const string Login = "login";
        public const string Register = "register";
    }

    public static class RateLimitingConfiguration
    {
        private const int SegmentsPerWindow = 6;
        private static readonly Dictionary<string, TimeSpan> SegmentDurations = new();

        // Per client IP, sliding window, in-memory (per API instance).
        // Apply with [EnableRateLimiting(RateLimitPolicies.X)].
        public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, cancellationToken) =>
                {
                    // Sliding window limiters do not report RetryAfter; fall back to one segment of the policy's window
                    // (the longest wait until the oldest segment expires and frees permits).
                    var policy = context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
                    TimeSpan? retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var reported)
                        ? reported
                        : policy is not null && SegmentDurations.TryGetValue(policy, out var segment) ? segment : null;

                    if (retryAfter is { } delay)
                    {
                        context.HttpContext.Response.Headers.RetryAfter =
                            ((int)Math.Ceiling(delay.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                    }

                    await Results
                        .Problem(statusCode: StatusCodes.Status429TooManyRequests, title: "Too many requests. Try again later.")
                        .ExecuteAsync(context.HttpContext);
                };

                AddIpPolicy(options, RateLimitPolicies.Login, configuration.GetSection("RateLimiting:Login"), defaultPermitLimit: 10, defaultWindowSeconds: 60);
                AddIpPolicy(options, RateLimitPolicies.Register, configuration.GetSection("RateLimiting:Register"), defaultPermitLimit: 5, defaultWindowSeconds: 300);
            });

            return services;
        }

        private static void AddIpPolicy(RateLimiterOptions options, string policyName, IConfigurationSection section, int defaultPermitLimit, int defaultWindowSeconds)
        {
            var permitLimit = section.GetValue("PermitLimit", defaultPermitLimit);
            var window = TimeSpan.FromSeconds(section.GetValue("WindowSeconds", defaultWindowSeconds));
            SegmentDurations[policyName] = window / SegmentsPerWindow;

            options.AddPolicy(policyName, httpContext =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = window,
                        SegmentsPerWindow = SegmentsPerWindow,
                        QueueLimit = 0
                    }));
        }
    }
}
