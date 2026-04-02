namespace PentestHub.API.Data.Models;

public enum AbuseSeverity
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public class AbuseFlag
{
    public int FlagId { get; set; }
    public int UserId { get; set; }
    public string Reason { get; set; } = string.Empty;          // Human-readable reason
    public AbuseSeverity Severity { get; set; }
    public DateTime FlaggedAt { get; set; } = DateTime.UtcNow;
    public bool IsResolved { get; set; } = false;
    public DateTime? ResolvedAt { get; set; }
    public int? ResolvedByAdminId { get; set; }                  // Admin who resolved
    public string? Notes { get; set; }                           // Admin notes
    public string? TriggerMetadata { get; set; }                // JSON: extra context (IP, request count, etc.)

    public User? User { get; set; }
}
