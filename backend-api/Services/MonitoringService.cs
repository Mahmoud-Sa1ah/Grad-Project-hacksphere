using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class MonitoringService : IMonitoringService
{
    private readonly ApplicationDbContext _context;

    public MonitoringService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MonitoringMetricsDto> GetSystemMetricsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        // Aggregate today's summaries
        var todaySummaries = await _context.AIUsageSummaries
            .Where(s => s.Date == today && s.PeriodType == UsagePeriodType.Daily)
            .ToListAsync();

        // Aggregate this month's summaries
        var monthSummaries = await _context.AIUsageSummaries
            .Where(s => s.Date == monthStart && s.PeriodType == UsagePeriodType.Monthly)
            .ToListAsync();

        // Active abuse flags
        var abuseFlagsCount = await _context.AbuseFlags
            .CountAsync(f => !f.IsResolved && f.Severity >= AbuseSeverity.High);

        // Top consumers today
        var topConsumerIds = todaySummaries
            .OrderByDescending(s => s.TotalTokens)
            .Take(10)
            .Select(s => s.UserId)
            .ToList();

        var topUsers = await _context.Users
            .Where(u => topConsumerIds.Contains(u.UserId))
            .ToListAsync();

        var topConsumers = todaySummaries
            .Where(s => topConsumerIds.Contains(s.UserId))
            .OrderByDescending(s => s.TotalTokens)
            .Select(s =>
            {
                var user = topUsers.FirstOrDefault(u => u.UserId == s.UserId);
                return new TopConsumerDto
                {
                    UserId = s.UserId,
                    UserName = user?.Name ?? "Unknown",
                    Email = user?.Email ?? "Unknown",
                    RequestsToday = s.TotalRequests,
                    TokensToday = s.TotalTokens,
                    CostToday = s.TotalCostUsd,
                    PlanName = "Free" // Loaded separately if needed
                };
            })
            .ToList();

        var planDist = await GetPlanDistributionAsync();

        return new MonitoringMetricsDto
        {
            TotalRequestsToday = todaySummaries.Sum(s => s.TotalRequests),
            TotalRequestsThisMonth = monthSummaries.Sum(s => s.TotalRequests),
            TotalCostToday = todaySummaries.Sum(s => s.TotalCostUsd),
            TotalCostThisMonth = monthSummaries.Sum(s => s.TotalCostUsd),
            ActiveUsersToday = todaySummaries.Count,
            BlockedRequestsToday = todaySummaries.Sum(s => s.BlockedRequests),
            AbuseFlagsActive = abuseFlagsCount,
            TopConsumers = topConsumers,
            PlanDistribution = planDist
        };
    }

    public async Task<UserUsageAdminDto> GetUserMetricsAsync(int userId)
    {
        var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) throw new Exception("User not found");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var dailySummary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == today
                && s.PeriodType == UsagePeriodType.Daily);

        var monthlySummary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == monthStart
                && s.PeriodType == UsagePeriodType.Monthly);

        // Lifetime aggregates
        var lifetimeLogs = await _context.AIUsageLogs
            .Where(l => l.UserId == userId)
            .GroupBy(l => l.UserId)
            .Select(g => new
            {
                TotalRequests = g.Count(),
                TotalTokens = (long)g.Sum(l => l.TotalTokens),
                TotalCost = g.Sum(l => l.EstimatedCostUsd)
            })
            .FirstOrDefaultAsync();

        var hasAbuseFlag = await _context.AbuseFlags
            .AnyAsync(f => f.UserId == userId && !f.IsResolved && f.Severity >= AbuseSeverity.High);

        var lastLog = await _context.AIUsageLogs
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.RequestedAt)
            .Select(l => l.RequestedAt)
            .FirstOrDefaultAsync();

        var sub = await _context.UserSubscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync();

        return new UserUsageAdminDto
        {
            UserId = userId,
            UserName = user.Name,
            Email = user.Email,
            PlanName = sub?.Plan?.Name ?? "Free",
            TotalRequestsLifetime = lifetimeLogs?.TotalRequests ?? 0,
            TotalTokensLifetime = lifetimeLogs?.TotalTokens ?? 0,
            TotalCostLifetime = lifetimeLogs?.TotalCost ?? 0,
            RequestsThisMonth = monthlySummary?.TotalRequests ?? 0,
            TokensThisMonth = monthlySummary?.TotalTokens ?? 0,
            CostThisMonth = monthlySummary?.TotalCostUsd ?? 0,
            HasActiveAbuseFlag = hasAbuseFlag,
            LastRequestAt = lastLog == default ? null : lastLog
        };
    }

    public async Task<List<UserUsageAdminDto>> GetAllUsersMetricsAsync(int page = 1, int pageSize = 50)
    {
        var monthStart = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        // Get all monthly summaries for this month
        var summaries = await _context.AIUsageSummaries
            .Where(s => s.Date == monthStart && s.PeriodType == UsagePeriodType.Monthly)
            .OrderByDescending(s => s.TotalTokens)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var userIds = summaries.Select(s => s.UserId).ToList();
        var users = await _context.Users.Where(u => userIds.Contains(u.UserId)).ToListAsync();
        var abusedUserIds = await _context.AbuseFlags
            .Where(f => userIds.Contains(f.UserId) && !f.IsResolved && f.Severity >= AbuseSeverity.High)
            .Select(f => f.UserId)
            .Distinct()
            .ToListAsync();

        var subs = await _context.UserSubscriptions
            .Include(s => s.Plan)
            .Where(s => userIds.Contains(s.UserId) && s.IsActive)
            .ToListAsync();

        return summaries.Select(s =>
        {
            var user = users.FirstOrDefault(u => u.UserId == s.UserId);
            var sub = subs.FirstOrDefault(sub => sub.UserId == s.UserId);
            return new UserUsageAdminDto
            {
                UserId = s.UserId,
                UserName = user?.Name ?? "Unknown",
                Email = user?.Email ?? "Unknown",
                PlanName = sub?.Plan?.Name ?? "Free",
                RequestsThisMonth = s.TotalRequests,
                TokensThisMonth = s.TotalTokens,
                CostThisMonth = s.TotalCostUsd,
                HasActiveAbuseFlag = abusedUserIds.Contains(s.UserId),
                LastRequestAt = s.LastUpdatedAt
            };
        }).ToList();
    }

    public async Task<Dictionary<string, int>> GetPlanDistributionAsync()
    {
        var plans = await _context.SubscriptionPlans.ToListAsync();
        var activeSubs = await _context.UserSubscriptions
            .Where(s => s.IsActive)
            .GroupBy(s => s.PlanId)
            .Select(g => new { PlanId = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalUsers = await _context.Users.CountAsync();
        var subscribedUsers = activeSubs.Sum(s => s.Count);
        var freeUsers = Math.Max(0, totalUsers - subscribedUsers);

        var result = new Dictionary<string, int> { { "Free", freeUsers } };
        foreach (var sub in activeSubs)
        {
            var plan = plans.FirstOrDefault(p => p.PlanId == sub.PlanId);
            if (plan != null)
                result[plan.Name] = sub.Count;
        }

        return result;
    }

    public async Task<List<DailyCostDto>> GetDailyCostBreakdownAsync(int days = 30)
    {
        var startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-days));

        return await _context.AIUsageSummaries
            .Where(s => s.PeriodType == UsagePeriodType.Daily && s.Date >= startDate)
            .GroupBy(s => s.Date)
            .Select(g => new DailyCostDto
            {
                Date = g.Key,
                TotalCost = g.Sum(s => s.TotalCostUsd),
                TotalRequests = g.Sum(s => s.TotalRequests),
                TotalTokens = g.Sum(s => s.TotalTokens)
            })
            .OrderBy(d => d.Date)
            .ToListAsync();
    }
}
