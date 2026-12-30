using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using UgandaGeoDataApi.Features.Uganda;

namespace UgandaGeoDataApi.Infrastructure;

public static class RateLimiting
{
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var limit = configuration.GetSection("RateLimiting").Get<RateLimitOptions>() ?? new RateLimitOptions();

        if (limit.HitLimit <= 0 || limit.DurationSeconds <= 0)
        {
            throw new InvalidOperationException("RateLimiting:HitLimit and RateLimiting:DurationSeconds must be above zero.");
        }

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                if (!context.Request.Path.StartsWithSegments("/api"))
                {
                    return RateLimitPartition.GetNoLimiter(string.Empty);
                }

                var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText;

                return RateLimitPartition.GetFixedWindowLimiter(
                    $"{context.Connection.RemoteIpAddress}|{route}",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = limit.HitLimit,
                        Window = TimeSpan.FromSeconds(limit.DurationSeconds)
                    });
            });
            options.OnRejected = async (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

                await problemDetails.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too many requests. Please wait and try again."
                    }
                });
            };
        });
    }
}
