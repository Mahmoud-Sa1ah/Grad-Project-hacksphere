using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class RateLimitService : IRateLimitService
{
    private readonly ApplicationDbContext _context;

    public RateLimitService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RateLimitCheckResult> CheckAndIncrementAsync(int userId, SubscriptionPlan plan)
    {
        var now = DateTime.UtcNow;

        // Check per-minute window
        var minuteResult = await CheckWindow(userId, RateLimitWindowType.Minute, now,
            TimeSpan.FromMinutes(1), plan.RequestsPerMinute);

        if (minuteResult.IsLimited)
            return minuteResult;

        // Check per-hour window
        var hourResult = await CheckWindow(userId, RateLimitWindowType.Hour, now,
            TimeSpan.FromHours(1), plan.RequestsPerHour);

        if (hourResult.IsLimited)
            return hourResult;

        // Neither is limited — save increments
        await _context.SaveChangesAsync();

        return new RateLimitCheckResult
        {
            IsLimited = false,
            WindowType = "None",
            CurrentCount = minuteResult.CurrentCount,
            Limit = plan.RequestsPerMinute,
            RetryAfterSeconds = 0
        };
    }

    private async Task<RateLimitCheckResult> CheckWindow(int userId, RateLimitWindowType windowType,
        DateTime now, TimeSpan windowDuration, int limit)
    {
        var windowStart = now - windowDuration;

        var record = await _context.AIRateLimits
            .FirstOrDefaultAsync(r => r.UserId == userId && r.WindowType == windowType);

        if (record == null)
        {
            // First request ever — create record
            record = new AIRateLimit
            {
                UserId = userId,
                WindowType = windowType,
                WindowStart = now,
                RequestCount = 1,
                LastRequestAt = now
            };
            _context.AIRateLimits.Add(record);

            return new RateLimitCheckResult
            {
                IsLimited = false,
                WindowType = windowType.ToString(),
                CurrentCount = 1,
                Limit = limit,
                RetryAfterSeconds = 0
            };
        }

        // Check if the window has expired — if so, reset it
        if (record.WindowStart < windowStart)
        {
            record.WindowStart = now;
            record.RequestCount = 1;
            record.LastRequestAt = now;

            return new RateLimitCheckResult
            {
                IsLimited = false,
                WindowType = windowType.ToString(),
                CurrentCount = 1,
                Limit = limit,
                RetryAfterSeconds = 0
            };
        }

        // Window is still active — check count
        if (limit > 0 && record.RequestCount >= limit)
        {
            var windowEnd = record.WindowStart + windowDuration;
            var retryAfter = (int)(windowEnd - now).TotalSeconds + 1;

            return new RateLimitCheckResult
            {
                IsLimited = true,
                WindowType = windowType.ToString(),
                CurrentCount = record.RequestCount,
                Limit = limit,
                RetryAfterSeconds = Math.Max(1, retryAfter)
            };
        }

        // Allowed — increment
        record.RequestCount++;
        record.LastRequestAt = now;

        return new RateLimitCheckResult
        {
            IsLimited = false,
            WindowType = windowType.ToString(),
            CurrentCount = record.RequestCount,
            Limit = limit,
            RetryAfterSeconds = 0
        };
    }

    public async Task<RateLimitCheckResult> GetRateLimitStatusAsync(int userId, SubscriptionPlan plan)
    {
        var now = DateTime.UtcNow;
        var minuteRecord = await _context.AIRateLimits
            .FirstOrDefaultAsync(r => r.UserId == userId && r.WindowType == RateLimitWindowType.Minute);

        var windowStart = now - TimeSpan.FromMinutes(1);
        var currentMinuteCount = minuteRecord != null && minuteRecord.WindowStart >= windowStart
            ? minuteRecord.RequestCount : 0;

        return new RateLimitCheckResult
        {
            IsLimited = plan.RequestsPerMinute > 0 && currentMinuteCount >= plan.RequestsPerMinute,
            WindowType = "Minute",
            CurrentCount = currentMinuteCount,
            Limit = plan.RequestsPerMinute,
            RetryAfterSeconds = 0
        };
    }

    public async Task ResetUserRateLimitsAsync(int userId)
    {
        var records = await _context.AIRateLimits
            .Where(r => r.UserId == userId)
            .ToListAsync();

        _context.AIRateLimits.RemoveRange(records);
        await _context.SaveChangesAsync();
    }
}
