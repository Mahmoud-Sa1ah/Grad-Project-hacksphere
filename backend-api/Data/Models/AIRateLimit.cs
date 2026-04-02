namespace PentestHub.API.Data.Models;

public enum RateLimitWindowType
{
    Minute = 0,
    Hour = 1
}

public class AIRateLimit
{
    public int RateLimitId { get; set; }
    public int UserId { get; set; }
    public RateLimitWindowType WindowType { get; set; }
    public DateTime WindowStart { get; set; }                   // Start of the current window
    public int RequestCount { get; set; }                       // How many requests in this window
    public DateTime LastRequestAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
