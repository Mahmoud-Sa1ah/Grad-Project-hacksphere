using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class AbuseCheckResult
{
    public bool IsAbusive { get; set; }
    public string? Reason { get; set; }
    public AbuseSeverity Severity { get; set; }
    public bool ShouldBlock { get; set; }       // true for High/Critical = block the request
}

public interface IAbuseDetectionService
{
    /// <summary>
    /// Inspect an incoming AI request for abuse signals.
    /// Returns whether the request is flagged, and at what severity.
    /// </summary>
    Task<AbuseCheckResult> CheckForAbuseAsync(int userId, string inputText, AIRequestType requestType);

    /// <summary>Persist an abuse flag for a user.</summary>
    Task FlagUserAsync(int userId, string reason, AbuseSeverity severity, string? metadata = null);

    /// <summary>Returns true if user has an unresolved High or Critical flag.</summary>
    Task<bool> IsUserBlockedByAbuseAsync(int userId);

    /// <summary>Get all unresolved abuse flags (admin).</summary>
    Task<List<AbuseFlagDto>> GetActiveFlagsAsync();

    /// <summary>Resolve an abuse flag (admin).</summary>
    Task<bool> ResolveFlagAsync(int flagId, int adminUserId, string? notes);
}
