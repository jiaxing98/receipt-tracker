using System.Threading.RateLimiting;

namespace ReceiptTracker.Core.Middlewares;

public static class RateLimitingMiddlewares
{
    public const string IdentityPolicy = "identity";

    public static IServiceCollection AddIdentityRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimitingMiddlewares:Identity:PermitLimit", 30);
        var windowSeconds = configuration.GetValue("RateLimitingMiddlewares:Identity:WindowSeconds", 60);
        if (permitLimit <= 0 || windowSeconds <= 0)
            throw new InvalidOperationException("Identity rate limit and window must be positive.");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(IdentityPolicy, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.MapToIPv6().ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }
}
