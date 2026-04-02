using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class UsageCheckResult
{
    public bool Allowed { get; set; } = true;
    public string? BlockReason { get; set; }
    public string? UserMessage { get; set; }
    public string? UpgradeUrl { get; set; }
    public int HttpStatusCode { get; set; } = 200;
}

public interface IUsageTrackingService
{
    /// <summary>Log a single AI request. Call AFTER the API call with measured token counts.</summary>
    Task<AIUsageLog> LogRequestAsync(int userId, AIRequestType requestType, int inputTokens, int outputTokens,
        long durationMs, bool isSuccess, string? blockReason = null, string? errorMessage = null,
        string? ipAddress = null, int inputSizeBytes = 0);

    /// <summary>Upsert the daily usage summary for a user.</summary>
    Task UpdateDailySummaryAsync(int userId, DateOnly date, int tokenDelta, decimal costDelta, bool isBlocked);

    /// <summary>Upsert the monthly usage summary for a user.</summary>
    Task UpdateMonthlySummaryAsync(int userId, DateOnly monthStart, int tokenDelta, decimal costDelta, bool isBlocked);

    /// <summary>Get today's request count for a user from the summary table.</summary>
    Task<int> GetTodayRequestCountAsync(int userId);

    /// <summary>Get this month's request count for a user from the summary table.</summary>
    Task<int> GetMonthRequestCountAsync(int userId);

    /// <summary>Get this month's total tokens for a user from the summary table.</summary>
    Task<long> GetMonthTokenCountAsync(int userId);

    /// <summary>Build the UsageStatsDto for a user (combines plan info + summary data).</summary>
    Task<UsageStatsDto> GetUserUsageStatsAsync(int userId);

    /// <summary>Estimate token count from text using the ~4 chars/token heuristic.</summary>
    int EstimateTokens(string? text);

    /// <summary>Calculate USD cost from token counts. Uses config-driven pricing.</summary>
    decimal CalculateCost(int inputTokens, int outputTokens);
}
