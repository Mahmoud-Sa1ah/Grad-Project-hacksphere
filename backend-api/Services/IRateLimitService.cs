using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class RateLimitCheckResult
{
    public bool IsLimited { get; set; }
    public string WindowType { get; set; } = string.Empty;  // "Minute" or "Hour"
    public int CurrentCount { get; set; }
    public int Limit { get; set; }
    public int RetryAfterSeconds { get; set; }
}

public interface IRateLimitService
{
    /// <summary>
    /// Check per-minute and per-hour rate limits. Increments count if allowed.
    /// Returns whether request is allowed plus details if blocked.
    /// </summary>
    Task<RateLimitCheckResult> CheckAndIncrementAsync(int userId, SubscriptionPlan plan);

    /// <summary>Get current rate limit state for a user (read-only, no increment).</summary>
    Task<RateLimitCheckResult> GetRateLimitStatusAsync(int userId, SubscriptionPlan plan);

    /// <summary>Reset rate limits for a user (admin action).</summary>
    Task ResetUserRateLimitsAsync(int userId);
}
