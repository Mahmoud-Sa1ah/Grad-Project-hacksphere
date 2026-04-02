namespace PentestHub.API.Data.DTOs;

public class UsageStatsDto
{
    public int UserId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal PriceMonthly { get; set; }

    // Daily limits
    public int DailyRequests { get; set; }
    public int DailyLimit { get; set; }         // -1 = unlimited
    public double DailyUsagePercent { get; set; }

    // Monthly limits
    public int MonthlyRequests { get; set; }
    public int MonthlyLimit { get; set; }        // -1 = unlimited
    public double MonthlyUsagePercent { get; set; }

    // Token tracking
    public long TokensToday { get; set; }
    public long TokensThisMonth { get; set; }
    public long MonthlyTokenBudget { get; set; } // -1 = unlimited

    // Cost tracking
    public decimal CostToday { get; set; }
    public decimal CostThisMonth { get; set; }

    // Limits status
    public bool IsDailyLimitExceeded { get; set; }
    public bool IsMonthlyLimitExceeded { get; set; }
    public bool IsTokenBudgetExceeded { get; set; }
    public bool IsRateLimited { get; set; }

    // Dates
    public DateTime BillingCycleStart { get; set; }
    public DateTime NextResetDate { get; set; }
}

public class SubscriptionPlanDto
{
    public int PlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DailyLimit { get; set; }
    public int MonthlyLimit { get; set; }
    public int RequestsPerMinute { get; set; }
    public int RequestsPerHour { get; set; }
    public long MonthlyTokenBudget { get; set; }
    public decimal PriceMonthly { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public bool IsCurrentPlan { get; set; }
}

public class UpgradeRequestDto
{
    public int PlanId { get; set; }
}

public class UpgradeResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
}

public class MonitoringMetricsDto
{
    public int TotalRequestsToday { get; set; }
    public int TotalRequestsThisMonth { get; set; }
    public decimal TotalCostToday { get; set; }
    public decimal TotalCostThisMonth { get; set; }
    public int ActiveUsersToday { get; set; }
    public int BlockedRequestsToday { get; set; }
    public int AbuseFlagsActive { get; set; }
    public List<TopConsumerDto> TopConsumers { get; set; } = new();
    public Dictionary<string, int> PlanDistribution { get; set; } = new();
}

public class TopConsumerDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RequestsToday { get; set; }
    public long TokensToday { get; set; }
    public decimal CostToday { get; set; }
    public string PlanName { get; set; } = string.Empty;
}

public class UserUsageAdminDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public int TotalRequestsLifetime { get; set; }
    public long TotalTokensLifetime { get; set; }
    public decimal TotalCostLifetime { get; set; }
    public int RequestsThisMonth { get; set; }
    public long TokensThisMonth { get; set; }
    public decimal CostThisMonth { get; set; }
    public bool HasActiveAbuseFlag { get; set; }
    public DateTime? LastRequestAt { get; set; }
}

public class AbuseFlagDto
{
    public int FlagId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public DateTime FlaggedAt { get; set; }
    public bool IsResolved { get; set; }
    public string? Notes { get; set; }
}

public class SetUserPlanDto
{
    public int PlanId { get; set; }
    public string? Notes { get; set; }
}

public class ResolveFlagDto
{
    public string? Notes { get; set; }
}
