namespace PentestHub.API.Data.Models;

public class SubscriptionPlan
{
    public int PlanId { get; set; }
    public string Name { get; set; } = string.Empty;           // Free, Pro, Enterprise
    public int DailyRequestLimit { get; set; }                  // -1 = unlimited
    public int MonthlyRequestLimit { get; set; }                // -1 = unlimited
    public int RequestsPerMinute { get; set; }                  // Rate limit per minute
    public int RequestsPerHour { get; set; }                    // Rate limit per hour
    public long MonthlyTokenBudget { get; set; }                // -1 = unlimited
    public decimal PriceMonthly { get; set; }                   // USD
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;
    public string FeaturesJson { get; set; } = "[]";           // JSON array of feature strings
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
