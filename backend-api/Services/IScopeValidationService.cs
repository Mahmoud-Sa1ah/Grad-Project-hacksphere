using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public interface IScopeValidationService
{
    /// <summary>
    /// Validates that the target is allowed for the given user and mode.
    /// Returns the resolved IP address if validation passes.
    /// Throws UnauthorizedAccessException if the target is not allowed.
    /// </summary>
    Task<ScopeValidationResult> ValidateTargetAsync(int userId, string target, string scanMode);
}

public class ScopeValidationResult
{
    public bool IsAllowed { get; set; }
    public string ResolvedIP { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty; // Lab, Verified, Whitelist
    public string SanitizedTarget { get; set; } = string.Empty;
    public int? MatchedLabPort { get; set; }
    public string? DockerNetworkName { get; set; }
}
