using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class UsageTrackingService : IUsageTrackingService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ISubscriptionService _subscriptionService;

    // Gemini 1.5 Flash pricing (USD per 1M tokens)
    private decimal InputCostPer1MTokens => decimal.Parse(
        _configuration["AI:Pricing:InputPer1MTokens"] ?? "0.075");
    private decimal OutputCostPer1MTokens => decimal.Parse(
        _configuration["AI:Pricing:OutputPer1MTokens"] ?? "0.30");

    public UsageTrackingService(ApplicationDbContext context, IConfiguration configuration,
        ISubscriptionService subscriptionService)
    {
        _context = context;
        _configuration = configuration;
        _subscriptionService = subscriptionService;
    }

    public int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        // ~4 chars per token (standard heuristic for English text)
        return Math.Max(1, (int)Math.Ceiling(text.Length / 4.0));
    }

    public decimal CalculateCost(int inputTokens, int outputTokens)
    {
        var inputCost = (inputTokens / 1_000_000m) * InputCostPer1MTokens;
        var outputCost = (outputTokens / 1_000_000m) * OutputCostPer1MTokens;
        return Math.Round(inputCost + outputCost, 8);
    }

    public async Task<AIUsageLog> LogRequestAsync(int userId, AIRequestType requestType,
        int inputTokens, int outputTokens, long durationMs, bool isSuccess,
        string? blockReason = null, string? errorMessage = null,
        string? ipAddress = null, int inputSizeBytes = 0)
    {
        var totalTokens = inputTokens + outputTokens;
        var cost = CalculateCost(inputTokens, outputTokens);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var log = new AIUsageLog
        {
            UserId = userId,
            RequestType = requestType,
            InputTokens = inputTokens,
            OutputTokens = outputTokens,
            TotalTokens = totalTokens,
            EstimatedCostUsd = cost,
            RequestedAt = DateTime.UtcNow,
            DurationMs = durationMs,
            IsSuccess = isSuccess,
            BlockReason = blockReason,
            ErrorMessage = errorMessage,
            IpAddress = ipAddress,
            InputSizeBytes = inputSizeBytes
        };

        _context.AIUsageLogs.Add(log);

        // Update summaries for successful requests (blocked requests are tracked as blocked)
        var isBlocked = blockReason != null;
        await UpdateDailySummaryAsync(userId, today, totalTokens, cost, isBlocked);
        await UpdateMonthlySummaryAsync(userId, monthStart, totalTokens, cost, isBlocked);

        await _context.SaveChangesAsync();
        return log;
    }

    public async Task UpdateDailySummaryAsync(int userId, DateOnly date, int tokenDelta,
        decimal costDelta, bool isBlocked)
    {
        var summary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == date
                && s.PeriodType == UsagePeriodType.Daily);

        if (summary == null)
        {
            summary = new AIUsageSummary
            {
                UserId = userId,
                Date = date,
                PeriodType = UsagePeriodType.Daily,
                TotalRequests = 1,
                TotalTokens = tokenDelta,
                TotalCostUsd = costDelta,
                SuccessfulRequests = isBlocked ? 0 : 1,
                BlockedRequests = isBlocked ? 1 : 0,
                LastUpdatedAt = DateTime.UtcNow
            };
            _context.AIUsageSummaries.Add(summary);
        }
        else
        {
            summary.TotalRequests++;
            summary.TotalTokens += tokenDelta;
            summary.TotalCostUsd += costDelta;
            if (isBlocked) summary.BlockedRequests++;
            else summary.SuccessfulRequests++;
            summary.LastUpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task UpdateMonthlySummaryAsync(int userId, DateOnly monthStart, int tokenDelta,
        decimal costDelta, bool isBlocked)
    {
        var summary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == monthStart
                && s.PeriodType == UsagePeriodType.Monthly);

        if (summary == null)
        {
            summary = new AIUsageSummary
            {
                UserId = userId,
                Date = monthStart,
                PeriodType = UsagePeriodType.Monthly,
                TotalRequests = 1,
                TotalTokens = tokenDelta,
                TotalCostUsd = costDelta,
                SuccessfulRequests = isBlocked ? 0 : 1,
                BlockedRequests = isBlocked ? 1 : 0,
                LastUpdatedAt = DateTime.UtcNow
            };
            _context.AIUsageSummaries.Add(summary);
        }
        else
        {
            summary.TotalRequests++;
            summary.TotalTokens += tokenDelta;
            summary.TotalCostUsd += costDelta;
            if (isBlocked) summary.BlockedRequests++;
            else summary.SuccessfulRequests++;
            summary.LastUpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task<int> GetTodayRequestCountAsync(int userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var summary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == today
                && s.PeriodType == UsagePeriodType.Daily);
        return summary?.TotalRequests ?? 0;
    }

    public async Task<int> GetMonthRequestCountAsync(int userId)
    {
        var monthStart = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var summary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == monthStart
                && s.PeriodType == UsagePeriodType.Monthly);
        return summary?.TotalRequests ?? 0;
    }

    public async Task<long> GetMonthTokenCountAsync(int userId)
    {
        var monthStart = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var summary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == monthStart
                && s.PeriodType == UsagePeriodType.Monthly);
        return summary?.TotalTokens ?? 0;
    }

    public async Task<UsageStatsDto> GetUserUsageStatsAsync(int userId)
    {
        var plan = await _subscriptionService.GetUserPlanAsync(userId);
        var sub = await _subscriptionService.GetUserSubscriptionAsync(userId);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var dailySummary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == today
                && s.PeriodType == UsagePeriodType.Daily);

        var monthlySummary = await _context.AIUsageSummaries
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Date == monthStart
                && s.PeriodType == UsagePeriodType.Monthly);

        int dailyRequests = dailySummary?.SuccessfulRequests ?? 0;
        int monthlyRequests = monthlySummary?.SuccessfulRequests ?? 0;
        long tokensToday = dailySummary?.TotalTokens ?? 0;
        long tokensThisMonth = monthlySummary?.TotalTokens ?? 0;
        decimal costToday = dailySummary?.TotalCostUsd ?? 0;
        decimal costThisMonth = monthlySummary?.TotalCostUsd ?? 0;

        double dailyPct = plan.DailyRequestLimit > 0
            ? Math.Min(100, Math.Round((double)dailyRequests / plan.DailyRequestLimit * 100, 1))
            : 0;
        double monthlyPct = plan.MonthlyRequestLimit > 0
            ? Math.Min(100, Math.Round((double)monthlyRequests / plan.MonthlyRequestLimit * 100, 1))
            : 0;

        var nextReset = DateTime.UtcNow.Date.AddDays(1); // daily resets tomorrow midnight UTC

        return new UsageStatsDto
        {
            UserId = userId,
            PlanName = plan.Name,
            PriceMonthly = plan.PriceMonthly,
            DailyRequests = dailyRequests,
            DailyLimit = plan.DailyRequestLimit,
            DailyUsagePercent = dailyPct,
            MonthlyRequests = monthlyRequests,
            MonthlyLimit = plan.MonthlyRequestLimit,
            MonthlyUsagePercent = monthlyPct,
            TokensToday = tokensToday,
            TokensThisMonth = tokensThisMonth,
            MonthlyTokenBudget = plan.MonthlyTokenBudget,
            CostToday = costToday,
            CostThisMonth = costThisMonth,
            IsDailyLimitExceeded = plan.DailyRequestLimit > 0 && dailyRequests >= plan.DailyRequestLimit,
            IsMonthlyLimitExceeded = plan.MonthlyRequestLimit > 0 && monthlyRequests >= plan.MonthlyRequestLimit,
            IsTokenBudgetExceeded = plan.MonthlyTokenBudget > 0 && tokensThisMonth >= plan.MonthlyTokenBudget,
            IsRateLimited = false,
            BillingCycleStart = sub?.BillingCycleStart ?? monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            NextResetDate = nextReset
        };
    }
}
