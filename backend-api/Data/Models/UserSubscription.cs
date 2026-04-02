namespace PentestHub.API.Data.Models;

public class UserSubscription
{
    public int SubscriptionId { get; set; }
    public int UserId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }                      // null = ongoing
    public bool IsActive { get; set; } = true;
    public DateTime BillingCycleStart { get; set; } = DateTime.UtcNow; // Start of current billing month
    public string PaymentStatus { get; set; } = "Free";         // Free, Active, PastDue, Cancelled
    public string? ExternalSubscriptionId { get; set; }         // Stripe subscription ID (future)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public SubscriptionPlan? Plan { get; set; }
}
