namespace PentestHub.API.Data.Models;

public enum UsagePeriodType
{
    Daily = 0,
    Monthly = 1
}

public class AIUsageSummary
{
    public int SummaryId { get; set; }
    public int UserId { get; set; }
    public DateOnly Date { get; set; }                          // For daily: the day. For monthly: first day of month
    public UsagePeriodType PeriodType { get; set; }
    public int TotalRequests { get; set; }
    public long TotalTokens { get; set; }
    public decimal TotalCostUsd { get; set; }
    public int SuccessfulRequests { get; set; }
    public int BlockedRequests { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
