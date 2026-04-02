using PentestHub.API.Services;
using System.Security.Claims;
using System.Text.Json;

namespace PentestHub.API.Middleware;

/// <summary>
/// Middleware that enforces per-minute and per-hour rate limits for AI endpoints.
/// Must run BEFORE AIUsageLimitMiddleware.
/// Returns HTTP 429 Too Many Requests with Retry-After header when limit exceeded.
/// </summary>
public class AIRateLimitMiddleware
{
    private readonly RequestDelegate _next;

    public AIRateLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IRateLimitService rateLimitService,
        ISubscriptionService subscriptionService)
    {
        // Only intercept /api/ai/* routes
        if (!context.Request.Path.StartsWithSegments("/api/ai", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Skip rate limiting for read-only / info endpoints — these are NOT AI generation calls
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.EndsWith("/plans") || path.EndsWith("/usage") || path.EndsWith("/upgrade"))
        {
            await _next(context);
            return;
        }

        // Must be authenticated
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
        {
            await _next(context);
            return;
        }

        // Get user plan
        var plan = await subscriptionService.GetUserPlanAsync(userId);

        // Check + increment rate limit windows
        var result = await rateLimitService.CheckAndIncrementAsync(userId, plan);

        if (result.IsLimited)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers["Retry-After"] = result.RetryAfterSeconds.ToString();
            context.Response.ContentType = "application/json";

            var body = JsonSerializer.Serialize(new
            {
                error = "rate_limit_exceeded",
                message = $"Rate limit exceeded ({result.CurrentCount}/{result.Limit} per {result.WindowType.ToLower()}). Please wait {result.RetryAfterSeconds} seconds.",
                retryAfterSeconds = result.RetryAfterSeconds,
                windowType = result.WindowType,
                currentPlan = plan.Name,
                upgradeUrl = "/plans"
            });

            await context.Response.WriteAsync(body);
            return;
        }

        await _next(context);
    }
}
