namespace PentestHub.API.Data.Models;

public enum AIRequestType
{
    Chat = 0,
    ScanAnalyze = 1,
    LabFeedback = 2
}

public class AIUsageLog
{
    public long LogId { get; set; }
    public int UserId { get; set; }
    public AIRequestType RequestType { get; set; }
    public int InputTokens { get; set; }                        // Estimated input token count
    public int OutputTokens { get; set; }                       // Estimated output token count
    public int TotalTokens { get; set; }
    public decimal EstimatedCostUsd { get; set; }               // Calculated cost for this request
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public long DurationMs { get; set; }                        // API call duration
    public bool IsSuccess { get; set; } = true;
    public string? BlockReason { get; set; }                    // "RateLimit", "DailyLimit", "MonthlyLimit", "Abuse"
    public string? ErrorMessage { get; set; }
    public string? IpAddress { get; set; }
    public int InputSizeBytes { get; set; }                     // Raw input size for abuse detection

    public User? User { get; set; }
}
